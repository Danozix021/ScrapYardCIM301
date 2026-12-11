using System;
using UnityEngine;

namespace Scrapfall.Core
{
    // Saved loot box history: Scrap boxes bought (drives the price) and the pity counters.
    [CreateAssetMenu(fileName = "LootBoxState", menuName = "Scrapfall/Runtime/Loot Box State", order = 2)]
    public class LootBoxState : ScriptableObject
    {
        [NonSerialized] private int scrapBoxPurchases;
        [NonSerialized] private PityCounters pity;

        public event Action OnChanged;

        public int ScrapBoxPurchases => scrapBoxPurchases;

        public PityCounters Pity => pity;

        public void RegisterScrapPurchase()
        {
            scrapBoxPurchases++;
            OnChanged?.Invoke();
        }

        public void SetPity(PityCounters newPity)
        {
            pity = newPity;
            OnChanged?.Invoke();
        }

        public void SetAll(int newScrapBoxPurchases, PityCounters newPity)
        {
            scrapBoxPurchases = Mathf.Max(0, newScrapBoxPurchases);
            pity = newPity;
            OnChanged?.Invoke();
        }

        public void ResetAll()
        {
            SetAll(0, new PityCounters());
        }

        [ContextMenu("Debug: Log State")]
        private void DebugLogState()
        {
            Debug.Log($"[LootBoxState] Scrap boxes bought: {scrapBoxPurchases}  " +
                      $"Since Epic+: {pity.boxesSinceEpic}  Since Legendary: {pity.boxesSinceLegendary}", this);
        }
    }
}
