using System;
using Scrapfall.Data;
using UnityEngine;

namespace Scrapfall.Core
{
    [AddComponentMenu("Scrapfall/Core/Loot Box Shop")]
    public class LootBoxShop : MonoBehaviour
    {
        [Header("Data")]
        [SerializeField] private DropTable dropTable;
        [SerializeField] private DropTable premiumDropTable;
        [SerializeField] private BoxPricing pricing;

        [Header("Player state")]
        [SerializeField] private Wallet wallet;
        [SerializeField] private Inventory inventory;
        [SerializeField] private LootBoxState boxState;

        [Header("Debug")]
        [SerializeField] private bool logResults = true;

        public event Action<BoxOpenResult> BoxOpened;
        public event Action<string> PurchaseFailed;

        private LootBoxRoller roller;

        public int CurrentScrapPrice => pricing.GetScrapPrice(boxState.ScrapBoxPurchases);
        public int GemPrice => pricing.GemPrice;
        public int PremiumGemPrice => pricing.PremiumGemPrice;

        public bool CanAffordScrapBox => wallet.CanAfford(CurrencyType.Scrap, CurrentScrapPrice);
        public bool CanAffordGemBox => wallet.CanAfford(CurrencyType.Gems, GemPrice);
        public bool CanAffordPremiumBox => wallet.CanAfford(CurrencyType.Gems, PremiumGemPrice);

        private void Awake()
        {
            roller = new LootBoxRoller();
        }

        // Called from the Lobby buttons' OnClick.
        public void BuyWithScrap() => TryBuy(CurrencyType.Scrap, dropTable, CurrentScrapPrice);

        public void BuyWithGems() => TryBuy(CurrencyType.Gems, dropTable, GemPrice);

        public void BuyPremiumWithGems() => TryBuy(CurrencyType.Gems, premiumDropTable, PremiumGemPrice);

        private void TryBuy(CurrencyType currency, DropTable table, int price)
        {
            if (!HasAllReferences() || table == null)
            {
                Fail("LootBoxShop is missing references in the Inspector.");
                return;
            }

            // 1. Can they pay?
            if (!wallet.CanAfford(currency, price))
            {
                Fail($"Not enough {currency}: need {price}, have {wallet.Get(currency)}.");
                return;
            }

            RollResult roll = roller.Roll(table);
            if (!roll.IsValid)
            {
                Fail("The drop table couldn't produce an item. Check the DropTable warnings.");
                return;
            }

            wallet.TrySpend(currency, price);

            if (currency == CurrencyType.Scrap)
            {
                boxState.RegisterScrapPurchase();
            }

            AddItemResult itemResult = inventory.AddItem(roll.Item);
            if (itemResult.RefundScrap > 0)
            {
                wallet.Add(CurrencyType.Scrap, itemResult.RefundScrap);
            }

            BoxOpenResult result = new BoxOpenResult
            {
                Roll = roll,
                ItemResult = itemResult
            };

            if (logResults)
            {
                string boxName = table == premiumDropTable ? "Premium box" : "Box";
                Debug.Log($"[LootBoxShop] {boxName}: paid {price} {currency} -> {roll.Rarity.DisplayName} '{roll.Item.DisplayName}' " +
                          $"({itemResult.Outcome}, Lv {itemResult.NewLevel}" +
                          (itemResult.RefundScrap > 0 ? $", +{itemResult.RefundScrap} Scrap refund" : "") +
                          $"). Next Scrap price: {CurrentScrapPrice}", this);
            }

            BoxOpened?.Invoke(result);
        }

        private void Fail(string reason)
        {
            if (logResults)
            {
                Debug.LogWarning($"[LootBoxShop] Purchase failed: {reason}", this);
            }
            PurchaseFailed?.Invoke(reason);
        }

        private bool HasAllReferences()
        {
            return dropTable != null && pricing != null && wallet != null && inventory != null && boxState != null;
        }
    }
}
