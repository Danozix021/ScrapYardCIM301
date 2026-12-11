using System.Collections.Generic;
using Scrapfall.Data;
using UnityEngine;

namespace Scrapfall.Core
{
    /// <summary>
    /// The maths of opening a loot box. A plain C# class (not a MonoBehaviour):
    /// it changes NOTHING by itself - no currency, no inventory, no save.
    /// You give it a DropTable and the pity counters, it gives back a result.
    ///
    /// That's why both the real shop AND the testing tool can use it:
    /// the shop applies the result to the player, the tester just counts it.
    ///
    /// Roll order:
    ///   1. Pity check (if on): force Legendary, or force Epic-or-better.
    ///   2. Otherwise a normal weighted roll on the rarity chances.
    ///   3. Pick a random item of that rarity (every item of a rarity is equally likely).
    /// </summary>
    public class LootBoxRoller
    {
        private readonly System.Random random;

        /// <summary>Random results every time (used by the shop).</summary>
        public LootBoxRoller()
        {
            random = new System.Random();
        }

        /// <summary>
        /// Same seed = same sequence of results. Handy for the testing tool,
        /// so a simulation can be repeated exactly for your documentation.
        /// </summary>
        public LootBoxRoller(int seed)
        {
            random = new System.Random(seed);
        }

        /// <summary>Rolls one box. Does not change the pity counters - see AdvancePity.</summary>
        public RollResult Roll(DropTable table, PityCounters pity)
        {
            RollResult result = new RollResult();
            if (table == null)
            {
                Debug.LogError("[LootBoxRoller] No DropTable given.");
                return result;
            }

            // 1. Pity: Legendary pity is checked first because it's the stronger guarantee.
            if (table.UsePity)
            {
                if (table.LegendaryPityRarity != null && pity.boxesSinceLegendary >= table.LegendaryPityThreshold)
                {
                    result.Rarity = RollRarity(table, table.LegendaryPityRarity);
                    result.WasPity = true;
                }
                else if (table.EpicPityRarity != null && pity.boxesSinceEpic >= table.EpicPityThreshold)
                {
                    // Rolls between Epic and Legendary using their normal weights (10 vs 3 -> ~77% / ~23%).
                    result.Rarity = RollRarity(table, table.EpicPityRarity);
                    result.WasPity = true;
                }
            }

            // 2. Normal roll if pity didn't trigger.
            if (result.Rarity == null)
            {
                result.Rarity = RollRarity(table, null);
            }

            // 3. Random item of that rarity.
            result.Item = PickItem(table, result.Rarity);

            if (!result.IsValid)
            {
                Debug.LogError($"[LootBoxRoller] Could not roll an item from '{table.name}'. Check the DropTable warnings.", table);
            }
            return result;
        }

        /// <summary>
        /// Returns the pity counters AFTER a box gave 'rolled' rarity.
        /// Getting Epic-or-better resets the Epic counter, getting Legendary resets the Legendary counter;
        /// otherwise they go up by 1. Counters keep counting even when pity is off,
        /// so turning pity on later works straight away.
        /// </summary>
        public static PityCounters AdvancePity(PityCounters pity, RarityData rolled, DropTable table)
        {
            if (rolled == null || table == null)
            {
                return pity;
            }

            if (table.EpicPityRarity != null)
            {
                pity.boxesSinceEpic = rolled.IsAtLeast(table.EpicPityRarity) ? 0 : pity.boxesSinceEpic + 1;
            }

            if (table.LegendaryPityRarity != null)
            {
                pity.boxesSinceLegendary = rolled.IsAtLeast(table.LegendaryPityRarity) ? 0 : pity.boxesSinceLegendary + 1;
            }

            return pity;
        }

        /// <summary>
        /// Weighted random pick of a rarity.
        /// If 'minimum' is set, only rarities of that tier or higher can come out (used by pity).
        ///
        /// How a weighted roll works: line the weights up end to end
        /// (Common 0-60, Rare 60-87, Epic 87-97, Legendary 97-100), pick a random
        /// point between 0 and the total, and see whose section it lands in.
        /// </summary>
        private RarityData RollRarity(DropTable table, RarityData minimum)
        {
            float total = 0f;
            foreach (RarityWeight row in table.RarityWeights)
            {
                if (IsEligible(row, minimum))
                {
                    total += row.weight;
                }
            }

            // Nothing to roll between (e.g. all weights 0) -> fall back to the minimum rarity.
            if (total <= 0f)
            {
                return minimum;
            }

            double point = random.NextDouble() * total;
            RarityData lastEligible = null;

            foreach (RarityWeight row in table.RarityWeights)
            {
                if (!IsEligible(row, minimum))
                {
                    continue;
                }

                lastEligible = row.rarity;
                point -= row.weight;
                if (point < 0)
                {
                    return row.rarity;
                }
            }

            // Only reached through tiny floating-point rounding; return the last valid rarity.
            return lastEligible;
        }

        private static bool IsEligible(RarityWeight row, RarityData minimum)
        {
            return row != null
                && row.rarity != null
                && row.weight > 0f
                && (minimum == null || row.rarity.IsAtLeast(minimum));
        }

        private ItemData PickItem(DropTable table, RarityData rarity)
        {
            if (rarity == null)
            {
                return null;
            }

            List<ItemData> pool = table.GetItemsOfRarity(rarity);
            if (pool.Count == 0)
            {
                return null;
            }
            return pool[random.Next(pool.Count)];
        }
    }
}
