using System;
using System.Collections.Generic;
using Scrapfall.Data;
using UnityEngine;

namespace Scrapfall.Core
{
    /// <summary>
    /// Which items the player owns and at what level.
    ///
    /// Like the Wallet, it's a shared ScriptableObject asset so both scenes can use it.
    /// - First copy of an item  -> level 1
    /// - Duplicate              -> +1 level, up to Max Level
    /// - Duplicate of maxed item -> no level, returns a Scrap refund amount instead
    ///
    /// The Inventory does NOT give the refund itself; it just reports it. Whoever
    /// added the item (the LootBoxShop) puts the Scrap in the Wallet. This keeps
    /// the Inventory independent of the Wallet.
    /// </summary>
    [CreateAssetMenu(fileName = "Inventory", menuName = "Scrapfall/Runtime/Inventory", order = 1)]
    public class Inventory : ScriptableObject
    {
        [Header("Rules")]
        [Tooltip("Max level and refund amount for duplicates.")]
        [SerializeField] private ItemLevelSettings levelSettings;

        [Header("All items in the game")]
        [Tooltip("Drag in EVERY ItemData. Used to turn saved IDs back into items, " +
                 "and to show owned items in a fixed order.")]
        [SerializeField] private List<ItemData> allItems = new List<ItemData>();

        // Runtime data: item -> level. Not stored in the asset; the SaveSystem fills it.
        [NonSerialized] private Dictionary<ItemData, int> levels;

        // Creates the dictionary the first time it's needed.
        private Dictionary<ItemData, int> Levels => levels ??= new Dictionary<ItemData, int>();

        /// <summary>Fired whenever an item is added, levelled, or the inventory is reloaded/cleared.</summary>
        public event Action OnChanged;

        public IReadOnlyList<ItemData> AllItems => allItems;
        public int OwnedCount => Levels.Count;

        public int MaxLevel
        {
            get
            {
                if (levelSettings == null)
                {
                    Debug.LogError($"[Inventory] '{name}' has no Item Level Settings assigned.", this);
                    return 1;
                }
                return levelSettings.MaxLevel;
            }
        }

        /// <summary>Level of an item, or 0 if not owned.</summary>
        public int GetLevel(ItemData item)
        {
            if (item != null && Levels.TryGetValue(item, out int level))
            {
                return level;
            }
            return 0;
        }

        public bool Owns(ItemData item) => GetLevel(item) > 0;

        public bool IsMaxed(ItemData item) => GetLevel(item) >= MaxLevel;

        /// <summary>Owned items in the same order as the All Items list (stable order for the UI).</summary>
        public List<OwnedItem> GetOwnedItems()
        {
            List<OwnedItem> result = new List<OwnedItem>();
            foreach (ItemData item in allItems)
            {
                int level = GetLevel(item);
                if (level > 0)
                {
                    result.Add(new OwnedItem(item, level));
                }
            }
            return result;
        }

        /// <summary>
        /// Gives the player one copy of an item and returns what happened.
        /// </summary>
        public AddItemResult AddItem(ItemData item)
        {
            if (item == null)
            {
                return new AddItemResult(null, AddItemOutcome.Failed, 0, 0);
            }

            int currentLevel = GetLevel(item);
            int maxLevel = MaxLevel;

            // Already maxed: no level up, report a refund instead.
            if (currentLevel >= maxLevel)
            {
                int refund = levelSettings != null ? levelSettings.MaxedDuplicateRefund : 0;
                return new AddItemResult(item, AddItemOutcome.MaxedRefund, currentLevel, refund);
            }

            int newLevel = currentLevel + 1;
            Levels[item] = newLevel;
            OnChanged?.Invoke();

            AddItemOutcome outcome = currentLevel == 0 ? AddItemOutcome.NewItem : AddItemOutcome.LevelledUp;
            return new AddItemResult(item, outcome, newLevel, 0);
        }

        /// <summary>Finds an item by its Item Id (used when loading a save).</summary>
        public ItemData FindById(string itemId)
        {
            foreach (ItemData item in allItems)
            {
                if (item != null && item.ItemId == itemId)
                {
                    return item;
                }
            }
            return null;
        }

        /// <summary>
        /// Replaces the whole inventory in one go (used by the SaveSystem when loading).
        /// Levels are clamped to 1..MaxLevel in case you lowered Max Level since saving.
        /// </summary>
        public void SetAll(IEnumerable<OwnedItem> items)
        {
            Levels.Clear();
            int maxLevel = MaxLevel;
            foreach (OwnedItem owned in items)
            {
                if (owned.Item != null && owned.Level > 0)
                {
                    Levels[owned.Item] = Mathf.Clamp(owned.Level, 1, maxLevel);
                }
            }
            OnChanged?.Invoke();
        }

        /// <summary>Removes every item (new save / Reset Save).</summary>
        public void Clear()
        {
            Levels.Clear();
            OnChanged?.Invoke();
        }

        [ContextMenu("Debug: Log Contents")]
        private void DebugLogContents()
        {
            string text = $"[Inventory] {OwnedCount} item(s) owned:";
            foreach (OwnedItem owned in GetOwnedItems())
            {
                text += $"\n  {owned.Item.DisplayName} - Lv {owned.Level}/{MaxLevel}";
            }
            Debug.Log(text, this);
        }
    }
}
