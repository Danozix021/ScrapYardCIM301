using System.Collections.Generic;
using UnityEngine;

namespace Scrapfall.Data
{
    /// <summary>
    /// One rarity and its chance in this drop table.
    /// [System.Serializable] lets Unity show it as a row in a list in the Inspector.
    /// </summary>
    [System.Serializable]
    public class RarityWeight
    {
        [Tooltip("The rarity this row is about.")]
        public RarityData rarity;

        [Tooltip("Chance of this rarity in %. All rows should add up to 100.")]
        [Min(0f)] public float weight;
    }

    /// <summary>
    /// Everything a loot box needs to know to roll a reward:
    /// - the chance of each rarity,
    /// - the list of items that can drop,
    /// - the optional pity rules.
    /// It does NOT roll anything itself; the LootBoxRoller (step 2) does that.
    /// </summary>
    [CreateAssetMenu(fileName = "DropTable", menuName = "Scrapfall/Data/Drop Table", order = 3)]
    public class DropTable : ScriptableObject
    {
        // Floats can be slightly off (e.g. 99.99999), so we allow a tiny difference
        // before warning that the total is not 100. This is not a balancing value.
        private const float TargetTotal = 100f;
        private const float TotalTolerance = 0.01f;

        [Header("Rarity chances (should add up to 100%)")]
        [Tooltip("One row per rarity. Roll order: rarity first, then a random item of that rarity.")]
        [SerializeField] private List<RarityWeight> rarityWeights = new List<RarityWeight>();

        [Header("Items that can drop")]
        [Tooltip("Every item that can come out of this box. Each one needs a rarity that is in the list above.")]
        [SerializeField] private List<ItemData> items = new List<ItemData>();

        [Header("Pity system (optional)")]
        [Tooltip("If on, the player is guaranteed a good drop after a run of bad luck.")]
        [SerializeField] private bool usePity = false;

        [Tooltip("The lowest rarity that counts as 'Epic or better' (drag your Epic rarity here).")]
        [SerializeField] private RarityData epicPityRarity;

        [Tooltip("After this many boxes in a row WITHOUT Epic-or-better, the next box is guaranteed Epic-or-better.")]
        [SerializeField, Min(1)] private int epicPityThreshold = 10;

        [Tooltip("The rarity guaranteed by the second pity counter (drag your Legendary rarity here).")]
        [SerializeField] private RarityData legendaryPityRarity;

        [Tooltip("After this many boxes in a row WITHOUT Legendary, the next box is guaranteed Legendary.")]
        [SerializeField, Min(1)] private int legendaryPityThreshold = 40;

        // Remembers the last console warning so we don't spam the same message
        // every time you change a value in the Inspector. Not saved to the asset.
        [System.NonSerialized] private string lastLoggedProblems;

        public IReadOnlyList<RarityWeight> RarityWeights => rarityWeights;
        public IReadOnlyList<ItemData> Items => items;
        public bool UsePity => usePity;
        public RarityData EpicPityRarity => epicPityRarity;
        public int EpicPityThreshold => epicPityThreshold;
        public RarityData LegendaryPityRarity => legendaryPityRarity;
        public int LegendaryPityThreshold => legendaryPityThreshold;

        /// <summary>Sum of all rarity weights (should be 100).</summary>
        public float TotalWeight
        {
            get
            {
                float total = 0f;
                foreach (RarityWeight row in rarityWeights)
                {
                    if (row != null && row.rarity != null)
                    {
                        total += row.weight;
                    }
                }
                return total;
            }
        }

        /// <summary>
        /// The real chance of a rarity in %, worked out from the weights.
        /// Even if the weights don't add to 100, this always gives the true odds,
        /// which is what the lobby must show to the player.
        /// </summary>
        public float GetChancePercent(RarityData rarity)
        {
            float total = TotalWeight;
            if (rarity == null || total <= 0f)
            {
                return 0f;
            }

            float weight = 0f;
            foreach (RarityWeight row in rarityWeights)
            {
                if (row != null && row.rarity == rarity)
                {
                    weight += row.weight;
                }
            }
            return weight / total * TargetTotal;
        }

        /// <summary>All items in this table that have the given rarity.</summary>
        public List<ItemData> GetItemsOfRarity(RarityData rarity)
        {
            List<ItemData> result = new List<ItemData>();
            foreach (ItemData item in items)
            {
                if (item != null && item.Rarity == rarity)
                {
                    result.Add(item);
                }
            }
            return result;
        }

        /// <summary>
        /// Checks the table for setup mistakes and returns a list of readable problems.
        /// Used by the Inspector warning box and the console warning.
        /// </summary>
        public List<string> GetValidationProblems()
        {
            List<string> problems = new List<string>();

            // 1. Do the chances add up to 100%?
            float total = TotalWeight;
            if (Mathf.Abs(total - TargetTotal) > TotalTolerance)
            {
                problems.Add($"Rarity chances add up to {total:0.##}%, not {TargetTotal:0}%. " +
                             "Rolls still work (chances are scaled), but the numbers shown to players won't match what you typed.");
            }

            // 2. Every row needs a rarity, and every rarity that can roll needs at least one item.
            HashSet<RarityData> raritiesInTable = new HashSet<RarityData>();
            foreach (RarityWeight row in rarityWeights)
            {
                if (row == null || row.rarity == null)
                {
                    problems.Add("A rarity row has no Rarity assigned.");
                    continue;
                }

                if (!raritiesInTable.Add(row.rarity))
                {
                    problems.Add($"Rarity '{row.rarity.DisplayName}' is in the list more than once.");
                }

                if (row.weight > 0f && GetItemsOfRarity(row.rarity).Count == 0)
                {
                    problems.Add($"Rarity '{row.rarity.DisplayName}' can be rolled but has no items.");
                }
            }

            // 3. Every item needs a unique ID and a rarity that is in the table.
            HashSet<string> seenIds = new HashSet<string>();
            foreach (ItemData item in items)
            {
                if (item == null)
                {
                    problems.Add("The item list has an empty slot.");
                    continue;
                }

                if (string.IsNullOrWhiteSpace(item.ItemId))
                {
                    problems.Add($"Item '{item.name}' has no Item Id.");
                }
                else if (!seenIds.Add(item.ItemId))
                {
                    problems.Add($"Item Id '{item.ItemId}' is used by more than one item.");
                }

                if (item.Rarity == null)
                {
                    problems.Add($"Item '{item.name}' has no rarity.");
                }
                else if (!raritiesInTable.Contains(item.Rarity))
                {
                    problems.Add($"Item '{item.name}' has rarity '{item.Rarity.DisplayName}', which is not in this table, so it can never drop.");
                }
            }

            // 4. Pity needs both rarities assigned.
            if (usePity && (epicPityRarity == null || legendaryPityRarity == null))
            {
                problems.Add("Pity is ON but Epic Pity Rarity or Legendary Pity Rarity is empty.");
            }

            return problems;
        }

        /// <summary>
        /// Unity calls OnValidate in the Editor whenever a value changes in the Inspector.
        /// We use it to print a console warning if the table is set up wrong.
        /// </summary>
        private void OnValidate()
        {
            List<string> problems = GetValidationProblems();
            string combined = string.Join("\n", problems);

            // Only log when the list of problems actually changed.
            if (combined == lastLoggedProblems)
            {
                return;
            }
            lastLoggedProblems = combined;

            if (problems.Count > 0)
            {
                Debug.LogWarning($"[DropTable] '{name}' has {problems.Count} problem(s):\n{combined}", this);
            }
        }
    }
}
