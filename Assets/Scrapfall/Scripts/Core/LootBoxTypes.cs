using Scrapfall.Data;

namespace Scrapfall.Core
{
    public struct RollResult
    {
        public RarityData Rarity;
        public ItemData Item;

        public bool IsValid => Rarity != null && Item != null;
    }

    public struct BoxOpenResult
    {
        public RollResult Roll;
        public AddItemResult ItemResult;
    }
}
