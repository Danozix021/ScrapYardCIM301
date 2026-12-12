using UnityEngine;

namespace Scrapfall.Data
{
    // One item that can drop from a loot box, and how strong it is per level.
    [CreateAssetMenu(fileName = "Item_New", menuName = "Scrapfall/Data/Item", order = 1)]
    public class ItemData : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField] private string itemId = ""; // key in the save file, so it must be unique and stay the same
        [SerializeField] private string displayName = "New Item";

        [Header("Rarity")]
        [SerializeField] private RarityData rarity;

        [Header("Effect")]
        [SerializeField] private StatType statType = StatType.FireRate;
        [SerializeField, Min(0f)] private float valuePerLevel = 10f; // % for FireRate/MoveSpeed/ScrapGain, a whole number for the rest

        // Trim() removes accidental spaces/tabs typed around the ID.
        public string ItemId => itemId == null ? "" : itemId.Trim();
        public string DisplayName => displayName;
        public RarityData Rarity => rarity;
        public StatType StatType => statType;

        public float GetValueAtLevel(int level)
        {
            return valuePerLevel * Mathf.Max(0, level);
        }
    }
}
