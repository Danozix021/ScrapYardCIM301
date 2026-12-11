using Scrapfall.Data;

namespace Scrapfall.Core
{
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

    public enum AddItemOutcome
    {
        NewItem,        // first copy -> level 1
        LevelledUp,     // duplicate -> +1 level
        MaxedRefund,    // duplicate of a max-level item -> Scrap refund instead
        Failed          // no item given (shouldn't happen if data is set up right)
    }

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
