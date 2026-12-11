using Scrapfall.Data;

namespace Scrapfall.Core
{
    [System.Serializable]
    public struct PityCounters
    {
        public int boxesSinceEpic;       // boxes in a row without Epic-or-better
        public int boxesSinceLegendary;  // boxes in a row without Legendary
    }

    public struct RollResult
    {
        public RarityData Rarity;
        public ItemData Item;
        public bool WasPity;

        public bool IsValid => Rarity != null && Item != null;
    }

    public struct BoxOpenResult
    {
        public CurrencyType PaidWith;
        public int PricePaid;
        public RollResult Roll;
        public AddItemResult ItemResult;
    }
}
