using Scrapfall.Data;

namespace Scrapfall.Core
{
    /// <summary>An item the player owns and its level. Used for the owned-items list and saving.</summary>
    public struct OwnedItem
    {
        public ItemData Item;
        public int Level;

        public OwnedItem(ItemData item, int level)
        {
            Item = item;
            Level = level;
        }
    }

    /// <summary>What happened when an item was added to the inventory.</summary>
    public enum AddItemOutcome
    {
        NewItem,        // first copy -> level 1
        LevelledUp,     // duplicate -> +1 level
        MaxedRefund,    // duplicate of a max-level item -> Scrap refund instead
        Failed          // no item given (shouldn't happen if data is set up right)
    }

    /// <summary>Full result of adding an item, so the UI can say "NEW!", "Level 3!" or "+25 Scrap".</summary>
    public struct AddItemResult
    {
        public ItemData Item;
        public AddItemOutcome Outcome;
        public int NewLevel;
        public int RefundScrap;

        public AddItemResult(ItemData item, AddItemOutcome outcome, int newLevel, int refundScrap)
        {
            Item = item;
            Outcome = outcome;
            NewLevel = newLevel;
            RefundScrap = refundScrap;
        }
    }
}
