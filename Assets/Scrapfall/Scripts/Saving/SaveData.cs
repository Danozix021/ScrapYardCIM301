using System;
using System.Collections.Generic;

namespace Scrapfall.Saving
{
    /// <summary>
    /// Exactly what goes into the save file, as plain data.
    /// [Serializable] + public fields = Unity's JsonUtility can turn it into JSON text and back.
    /// Items are saved by their Item Id (text), not by the asset itself,
    /// because a file on disk can't hold a reference to a Unity asset.
    /// </summary>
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

    /// <summary>One owned item in the save file.</summary>
    [Serializable]
    public class SavedItem
    {
        public string id;
        public int level;
    }
}
