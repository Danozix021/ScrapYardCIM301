using UnityEngine;

namespace Scrapfall.Data
{
    /// <summary>
    /// Rules for levelling items with duplicates.
    /// Kept separate from the items so you can balance ALL items at once
    /// (e.g. try max level 3 vs 10) by changing one asset.
    /// </summary>
    [CreateAssetMenu(fileName = "ItemLevelSettings", menuName = "Scrapfall/Data/Item Level Settings", order = 2)]
    public class ItemLevelSettings : ScriptableObject
    {
        [Header("Levelling")]
        [Tooltip("Highest level an item can reach. A new item starts at level 1, " +
                 "each duplicate adds +1 level.")]
        [SerializeField, Min(1)] private int maxLevel = 5;

        [Header("Duplicates of maxed items")]
        [Tooltip("Scrap given back when you get a duplicate of an item that is already at max level.")]
        [SerializeField, Min(0)] private int maxedDuplicateRefund = 25;

        public int MaxLevel => maxLevel;
        public int MaxedDuplicateRefund => maxedDuplicateRefund;
    }
}
