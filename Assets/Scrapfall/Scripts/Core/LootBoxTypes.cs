using Scrapfall.Data;

namespace Scrapfall.Core
{
    /// <summary>
    /// The two pity counters. A small struct so the testing tool can keep its
    /// OWN copy while simulating, without touching the player's real counters.
    /// </summary>
    [System.Serializable]
    public struct PityCounters
    {
        public int boxesSinceEpic;       // boxes in a row without Epic-or-better
        public int boxesSinceLegendary;  // boxes in a row without Legendary
    }

    /// <summary>Result of ONE roll: which rarity, which item, and whether pity forced it.</summary>
    public struct RollResult
    {
        public RarityData Rarity;
        public ItemData Item;
        public bool WasPity;

        public bool IsValid => Rarity != null && Item != null;
    }

    /// <summary>
    /// Everything that happened when a box was BOUGHT and opened.
    /// The shop sends this out with its BoxOpened event so the UI can show it.
    /// </summary>
    public struct BoxOpenResult
    {
        public CurrencyType PaidWith;
        public int PricePaid;
        public RollResult Roll;
        public AddItemResult ItemResult;
    }
}
