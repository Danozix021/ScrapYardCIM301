using System;
using UnityEngine;

namespace Scrapfall.Core
{
    // Saved loot box history: how many Scrap boxes were bought (drives the Scrap price).
    [CreateAssetMenu(fileName = "LootBoxState", menuName = "Scrapfall/Runtime/Loot Box State", order = 2)]
    public class LootBoxState : ScriptableObject
    {
        [NonSerialized] private int scrapBoxPurchases;

        public event Action OnChanged;

        public int ScrapBoxPurchases => scrapBoxPurchases;

        public void RegisterScrapPurchase()
        {
            scrapBoxPurchases++;
            OnChanged?.Invoke();
        }

        public void SetAll(int newScrapBoxPurchases)
        {
            scrapBoxPurchases = Mathf.Max(0, newScrapBoxPurchases);
            OnChanged?.Invoke();
        }

        public void ResetAll()
        {
            SetAll(0);
        }
    }
}
