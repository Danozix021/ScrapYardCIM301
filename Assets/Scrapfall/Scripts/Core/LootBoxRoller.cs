using System.Collections.Generic;
using Scrapfall.Data;
using UnityEngine;

namespace Scrapfall.Core
{
    // The loot box maths: pity check, then a weighted rarity roll, then a random item of that rarity.
    // It doesn't change anything itself, so the shop and the roll simulator can both use it.
    public class LootBoxRoller
    {
        private readonly System.Random random;

        public LootBoxRoller()
        {
            random = new System.Random();
        }

        public LootBoxRoller(int seed)
        {
            random = new System.Random(seed);
        }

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
