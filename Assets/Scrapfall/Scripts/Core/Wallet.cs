using System;
using UnityEngine;

namespace Scrapfall.Core
{
    /// <summary>
    /// Holds the player's Scrap and Gems while the game runs.
    ///
    /// It is a ScriptableObject ASSET so the Lobby scene and the Game scene can both
    /// drag in the SAME wallet through the Inspector - no singletons, no Find().
    /// The balances themselves are [NonSerialized]: they are never written into the
    /// asset file. The SaveSystem fills them in from the save file at start-up.
    ///
    /// Anything that changes the balance fires OnChanged, so UI and the SaveSystem
    /// can react without the Wallet knowing they exist.
    /// </summary>
    [CreateAssetMenu(fileName = "Wallet", menuName = "Scrapfall/Runtime/Wallet", order = 0)]
    public class Wallet : ScriptableObject
    {
        [Header("New save / Reset Save")]
        [Tooltip("Scrap the player has on a brand new save (or after Reset Save).")]
        [SerializeField, Min(0)] private int startingScrap = 0;

        [Tooltip("Gems the player has on a brand new save (or after Reset Save).")]
        [SerializeField, Min(0)] private int startingGems = 0;

        [Header("Debug")]
        [Tooltip("Amount added by the 'Debug: Add Scrap' / 'Debug: Add Gems' right-click menu items.")]
        [SerializeField, Min(0)] private int debugAddAmount = 1000;

        // Runtime balances (not stored in the asset).
        [NonSerialized] private int scrap;
        [NonSerialized] private int gems;

        /// <summary>Fired every time Scrap or Gems change.</summary>
        public event Action OnChanged;

        public int Scrap => scrap;
        public int Gems => gems;

        /// <summary>Current balance of one currency.</summary>
        public int Get(CurrencyType currency)
        {
            return currency == CurrencyType.Scrap ? scrap : gems;
        }

        /// <summary>True if the player has at least 'amount' of this currency.</summary>
        public bool CanAfford(CurrencyType currency, int amount)
        {
            return amount >= 0 && Get(currency) >= amount;
        }

        /// <summary>Adds currency (e.g. Scrap from a run, Gems from the store).</summary>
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

        /// <summary>
        /// Removes currency only if the player can afford it.
        /// Returns false (and changes nothing) if they can't.
        /// </summary>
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

        /// <summary>Sets both balances at once. Used by the SaveSystem when loading.</summary>
        public void SetBalances(int newScrap, int newGems)
        {
            scrap = Mathf.Max(0, newScrap);
            gems = Mathf.Max(0, newGems);
            OnChanged?.Invoke();
        }

        /// <summary>Back to the starting values (new save / Reset Save).</summary>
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
