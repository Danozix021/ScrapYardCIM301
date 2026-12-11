using System;
using UnityEngine;

namespace Scrapfall.Core
{
    // The player's Scrap and Gems. Shared asset so both scenes use the same wallet.
    // The balances aren't stored in the asset, the SaveSystem loads them.
    [CreateAssetMenu(fileName = "Wallet", menuName = "Scrapfall/Runtime/Wallet", order = 0)]
    public class Wallet : ScriptableObject
    {
        [Header("New save / Reset Save")]
        [SerializeField, Min(0)] private int startingScrap = 0;
        [SerializeField, Min(0)] private int startingGems = 0;

        [Header("Debug")]
        [SerializeField, Min(0)] private int debugAddAmount = 1000;

        // Runtime balances (not stored in the asset).
        [NonSerialized] private int scrap;
        [NonSerialized] private int gems;

        public event Action OnChanged;

        public int Scrap => scrap;
        public int Gems => gems;

        public int Get(CurrencyType currency)
        {
            return currency == CurrencyType.Scrap ? scrap : gems;
        }

        public bool CanAfford(CurrencyType currency, int amount)
        {
            return amount >= 0 && Get(currency) >= amount;
        }

        public void Add(CurrencyType currency, int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            // Math.Min with 'long' stops the number wrapping around past int.MaxValue.
            int newValue = (int)Math.Min((long)Get(currency) + amount, int.MaxValue);
            SetValue(currency, newValue);
            OnChanged?.Invoke();
        }

        public bool TrySpend(CurrencyType currency, int amount)
        {
            if (!CanAfford(currency, amount))
            {
                return false;
            }

            SetValue(currency, Get(currency) - amount);
            OnChanged?.Invoke();
            return true;
        }

        public void SetBalances(int newScrap, int newGems)
        {
            scrap = Mathf.Max(0, newScrap);
            gems = Mathf.Max(0, newGems);
            OnChanged?.Invoke();
        }

        public void ResetToStartingValues()
        {
            SetBalances(startingScrap, startingGems);
        }

        private void SetValue(CurrencyType currency, int value)
        {
            if (currency == CurrencyType.Scrap)
            {
                scrap = value;
            }
            else
            {
                gems = value;
            }
        }

        // ---- Debug helpers: right-click the asset's header (or the ⋮ menu) in Play mode ----

        [ContextMenu("Debug: Add Scrap")]
        private void DebugAddScrap() => Add(CurrencyType.Scrap, debugAddAmount);

        [ContextMenu("Debug: Add Gems")]
        private void DebugAddGems() => Add(CurrencyType.Gems, debugAddAmount);

        [ContextMenu("Debug: Log Balances")]
        private void DebugLogBalances() => Debug.Log($"[Wallet] Scrap: {scrap}  Gems: {gems}", this);
    }
}
