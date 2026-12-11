using UnityEngine;

namespace Scrapfall.Data
{
    /// <summary>
    /// One item that can drop from a loot box (e.g. "Fire Rate Up").
    /// This is pure data: it says WHAT the item is and HOW STRONG it is per level.
    /// How many the player owns / what level it is lives in the Inventory (step 2).
    /// </summary>
    [CreateAssetMenu(fileName = "Item_New", menuName = "Scrapfall/Data/Item", order = 1)]
    public class ItemData : ScriptableObject
    {
        [Header("Identity")]
        [Tooltip("Unique ID saved in the save file, e.g. 'fire_rate_up'.\n" +
                 "Must be different for every item. Don't change it once you have save data, " +
                 "or players lose that item.")]
        [SerializeField] private string itemId = "";

        [Tooltip("Name shown in the UI.")]
        [SerializeField] private string displayName = "New Item";

        [Tooltip("Short text shown in the UI.")]
        [SerializeField, TextArea(2, 4)] private string description = "";

        [Tooltip("Icon shown in the UI. Any placeholder sprite is fine.")]
        [SerializeField] private Sprite icon;

        [Header("Rarity")]
        [Tooltip("Which rarity this item belongs to. The loot box rolls the rarity first, " +
                 "then picks a random item with that rarity.")]
        [SerializeField] private RarityData rarity;

        [Header("Effect")]
        [Tooltip("Which ship stat this item changes.")]
        [SerializeField] private StatType statType = StatType.FireRate;

        [Tooltip("How much the stat changes per item level. Level 3 = 3x this value.\n" +
                 "Unit depends on the stat: % for FireRate/MoveSpeed/ScrapGain, " +
                 "a whole count for lives, shots, drones, etc.")]
        [SerializeField, Min(0f)] private float valuePerLevel = 10f;

        // Trim() removes accidental spaces/tabs typed around the ID.
        public string ItemId => itemId == null ? "" : itemId.Trim();
        public string DisplayName => displayName;
        public string Description => description;
        public Sprite Icon => icon;
        public RarityData Rarity => rarity;
        public StatType StatType => statType;
        public float ValuePerLevel => valuePerLevel;

        /// <summary>Total effect of this item at a given level (linear scaling).</summary>
        public float GetValueAtLevel(int level)
        {
            return valuePerLevel * Mathf.Max(0, level);
        }
    }
}
