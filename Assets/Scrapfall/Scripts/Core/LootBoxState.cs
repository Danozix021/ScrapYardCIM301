using System;
using UnityEngine;

namespace Scrapfall.Core
{
    /// <summary>
    /// The player's loot box history that needs saving:
    /// - how many Scrap boxes they bought (this drives the Scrap price),
    /// - the pity counters (boxes since the last Epic+ / Legendary).
    ///
    /// Shared ScriptableObject asset, same idea as Wallet and Inventory.
    /// It only STORES numbers; the rules for changing them live in
    /// BoxPricing (price) and LootBoxRoller (pity).
    /// </summary>
    [CreateAssetMenu(fileName = "LootBoxState", menuName = "Scrapfall/Runtime/Loot Box State", order = 2)]
    public class LootBoxState : ScriptableObject
    {
        [NonSerialized] private int scrapBoxPurchases;
        [NonSerialized] private PityCounters pity;

        /// <summary>Fired whenever the purchase count or pity counters change.</summary>
        public event Action OnChanged;

        /// <summary>How many boxes were bought with Scrap. Gem boxes don't count.</summary>
        public int ScrapBoxPurchases => scrapBoxPurchases;

        public PityCounters Pity => pity;

        /// <summary>Call after a Scrap purchase so the next Scrap box costs more.</summary>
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

        /// <summary>Sets everything at once (used by the SaveSystem when loading).</summary>
        public void SetAll(int newScrapBoxPurchases, PityCounters newPity)
        {
            scrapBoxPurchases = Mathf.Max(0, newScrapBoxPurchases);
            pity = newPity;
            OnChanged?.Invoke();
        }

        /// <summary>Back to zero (new save / Reset Save).</summary>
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
