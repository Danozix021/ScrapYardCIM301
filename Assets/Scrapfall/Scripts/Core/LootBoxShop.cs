using System;
using Scrapfall.Data;
using UnityEngine;
using UnityEngine.Events;

namespace Scrapfall.Core
{
    /// <summary>
    /// Buying loot boxes. This is the one place where the pieces meet:
    ///   BoxPricing   -> how much it costs
    ///   Wallet       -> pay for it
    ///   LootBoxRoller + DropTable -> what comes out
    ///   LootBoxState -> price counter + pity counters
    ///   Inventory    -> give the item (and Scrap refund if maxed)
    ///
    /// UI buttons call BuyWithScrap() / BuyWithGems() from their OnClick.
    /// The result goes out through the BoxOpened event so any UI can show it,
    /// without the shop knowing about the UI.
    /// </summary>
    [AddComponentMenu("Scrapfall/Core/Loot Box Shop")]
    public class LootBoxShop : MonoBehaviour
    {
        [Header("Data")]
        [Tooltip("Rarity chances, items and pity rules.")]
        [SerializeField] private DropTable dropTable;

        [Tooltip("Scrap and Gem box prices.")]
        [SerializeField] private BoxPricing pricing;

        [Header("Player state (shared assets)")]
        [SerializeField] private Wallet wallet;
        [SerializeField] private Inventory inventory;
        [SerializeField] private LootBoxState boxState;

        [Header("Debug")]
        [Tooltip("Print every purchase result to the Console.")]
        [SerializeField] private bool logResults = true;

        [Header("Events (optional - e.g. sounds, particles)")]
        [Tooltip("Invoked after a box is opened successfully.")]
        [SerializeField] private UnityEvent onBoxOpened = new UnityEvent();

        [Tooltip("Invoked when a purchase fails (not enough currency, bad setup).")]
        [SerializeField] private UnityEvent onPurchaseFailed = new UnityEvent();

        /// <summary>Code events: UI scripts subscribe to these to show results.</summary>
        public event Action<BoxOpenResult> BoxOpened;
        public event Action<string> PurchaseFailed;

        private LootBoxRoller roller;

        /// <summary>Scrap price of the next box (goes up after every Scrap purchase).</summary>
        public int CurrentScrapPrice => pricing.GetScrapPrice(boxState.ScrapBoxPurchases);

        /// <summary>Gem price (never changes).</summary>
        public int GemPrice => pricing.GemPrice;

        public bool CanAffordScrapBox => wallet.CanAfford(CurrencyType.Scrap, CurrentScrapPrice);
        public bool CanAffordGemBox => wallet.CanAfford(CurrencyType.Gems, GemPrice);

        private void Awake()
        {
            roller = new LootBoxRoller();
        }

        // Public so a UI Button's OnClick can call them. ContextMenu lets you test without UI.
        [ContextMenu("Buy Box With Scrap")]
        public void BuyWithScrap() => TryBuy(CurrencyType.Scrap);

        [ContextMenu("Buy Box With Gems")]
        public void BuyWithGems() => TryBuy(CurrencyType.Gems);

        private void TryBuy(CurrencyType currency)
        {
            if (!HasAllReferences())
            {
                Fail("LootBoxShop is missing references in the Inspector.");
                return;
            }

            int price = currency == CurrencyType.Scrap ? CurrentScrapPrice : GemPrice;

            // 1. Can they pay?
            if (!wallet.CanAfford(currency, price))
            {
                Fail($"Not enough {currency}: need {price}, have {wallet.Get(currency)}.");
                return;
            }

            // 2. Roll BEFORE paying, so a broken drop table never eats the player's currency.
            RollResult roll = roller.Roll(dropTable, boxState.Pity);
            if (!roll.IsValid)
            {
                Fail("The drop table couldn't produce an item. Check the DropTable warnings.");
                return;
            }

            // 3. Pay.
            wallet.TrySpend(currency, price);

            // 4. Only Scrap purchases make the Scrap box more expensive.
            if (currency == CurrencyType.Scrap)
            {
                boxState.RegisterScrapPurchase();
            }

            // 5. Update pity (every box counts, Scrap or Gems).
            boxState.SetPity(LootBoxRoller.AdvancePity(boxState.Pity, roll.Rarity, dropTable));

            // 6. Give the item. If it was already maxed, pay out the Scrap refund.
            AddItemResult itemResult = inventory.AddItem(roll.Item);
            if (itemResult.RefundScrap > 0)
            {
                wallet.Add(CurrencyType.Scrap, itemResult.RefundScrap);
            }

            // 7. Tell everyone who's listening.
            BoxOpenResult result = new BoxOpenResult
            {
                PaidWith = currency,
                PricePaid = price,
                Roll = roll,
                ItemResult = itemResult
            };

            if (logResults)
            {
                Debug.Log($"[LootBoxShop] Paid {price} {currency} -> {roll.Rarity.DisplayName} '{roll.Item.DisplayName}' " +
                          $"({itemResult.Outcome}, Lv {itemResult.NewLevel}" +
                          (itemResult.RefundScrap > 0 ? $", +{itemResult.RefundScrap} Scrap refund" : "") +
                          (roll.WasPity ? ", PITY" : "") +
                          $"). Next Scrap price: {CurrentScrapPrice}", this);
            }

            BoxOpened?.Invoke(result);
            onBoxOpened.Invoke();
        }

        private void Fail(string reason)
        {
            if (logResults)
            {
                Debug.LogWarning($"[LootBoxShop] Purchase failed: {reason}", this);
            }
            PurchaseFailed?.Invoke(reason);
            onPurchaseFailed.Invoke();
        }

        private bool HasAllReferences()
        {
            return dropTable != null && pricing != null && wallet != null && inventory != null && boxState != null;
        }
    }
}
