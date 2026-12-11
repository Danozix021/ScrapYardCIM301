using UnityEngine;

namespace Scrapfall.Data
{
    // Max item level and the Scrap refund for duplicates of maxed items.
    [CreateAssetMenu(fileName = "ItemLevelSettings", menuName = "Scrapfall/Data/Item Level Settings", order = 2)]
    public class ItemLevelSettings : ScriptableObject
    {
        [Header("Levelling")]
        [SerializeField, Min(1)] private int maxLevel = 5;

        [Header("Duplicates of maxed items")]
        [SerializeField, Min(0)] private int maxedDuplicateRefund = 25;

        public int MaxLevel => maxLevel;
        public int MaxedDuplicateRefund => maxedDuplicateRefund;
    }
}
