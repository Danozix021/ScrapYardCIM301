using System;
using System.Collections.Generic;
using Scrapfall.Data;
using UnityEngine;

namespace Scrapfall.Core
{
  
    [CreateAssetMenu(fileName = "Inventory", menuName = "Scrapfall/Runtime/Inventory", order = 1)]
    public class Inventory : ScriptableObject
    {
        [Header("Rules")]
        [SerializeField] private ItemLevelSettings levelSettings;

        [Header("All items in the game")]
        [SerializeField] private List<ItemData> allItems = new List<ItemData>();

        // Runtime data: item -> level. Not stored in the asset; the SaveSystem fills it.
        [NonSerialized] private Dictionary<ItemData, int> levels;

        // Creates the dictionary the first time it's needed.
        private Dictionary<ItemData, int> Levels => levels ??= new Dictionary<ItemData, int>();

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
