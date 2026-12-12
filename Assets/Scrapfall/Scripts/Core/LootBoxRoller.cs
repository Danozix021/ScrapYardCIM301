using System.Collections.Generic;
using Scrapfall.Data;
using UnityEngine;

namespace Scrapfall.Core
{
    // The loot box maths: a weighted rarity roll, then a random item of that rarity.
    // It doesn't change any state itself; the shop applies the result.
    public class LootBoxRoller
    {
        private readonly System.Random random = new System.Random();

        public RollResult Roll(DropTable table)
        {
            RollResult result = new RollResult();
            if (table == null)
            {
                Debug.LogError("[LootBoxRoller] No DropTable given.");
                return result;
            }

            result.Rarity = RollRarity(table);
            result.Item = PickItem(table, result.Rarity);

            if (!result.IsValid)
            {
                Debug.LogError($"[LootBoxRoller] Could not roll an item from '{table.name}'. Check the DropTable warnings.", table);
            }
            return result;
        }

        private RarityData RollRarity(DropTable table)
        {
            float total = 0f;
            foreach (RarityWeight row in table.RarityWeights)
            {
                if (IsEligible(row))
                {
                    total += row.weight;
                }
            }

            // Nothing to roll between (e.g. all weights 0).
            if (total <= 0f)
            {
                return null;
            }

            double point = random.NextDouble() * total;
            RarityData lastEligible = null;

            foreach (RarityWeight row in table.RarityWeights)
            {
                if (!IsEligible(row))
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

        private static bool IsEligible(RarityWeight row)
        {
            return row != null && row.rarity != null && row.weight > 0f;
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
