using System;
using System.Collections.Generic;

namespace Scrapfall.Saving
{
    // What goes in the save file. Items are saved by their Item Id.
    [Serializable]
    public class SaveData
    {
        // Currencies
        public int scrap;
        public int gems;

        // Owned items + levels
        public List<SavedItem> items = new List<SavedItem>();

        // Loot box history
        public int scrapBoxPurchases;
        public int boxesSinceEpic;
        public int boxesSinceLegendary;
    }

    [Serializable]
    public class SavedItem
    {
        public string id;
        public int level;
    }
}
