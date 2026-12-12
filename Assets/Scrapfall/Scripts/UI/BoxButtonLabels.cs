using Scrapfall.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Scrapfall.LobbyUI
{
    [AddComponentMenu("Scrapfall/UI/Box Button Labels")]
    public class BoxButtonLabels : MonoBehaviour
    {
        [Header("Data")]
        [SerializeField] private LootBoxShop shop;
        [SerializeField] private Wallet wallet;
        [SerializeField] private LootBoxState boxState;

        [Header("Scrap box button")]
        [SerializeField] private Button scrapButton;
        [SerializeField] private TMP_Text scrapButtonLabel;

        [Header("Gem box button")]
        [SerializeField] private Button gemButton;
        [SerializeField] private TMP_Text gemButtonLabel;

        [Header("Premium Gem box button")]
        [SerializeField] private Button premiumButton;
        [SerializeField] private TMP_Text premiumButtonLabel;

        [Header("Wording")]
        [SerializeField] private string scrapLabelFormat = "Buy Box\n{0:N0} Scrap";
        [SerializeField] private string gemLabelFormat = "Buy Box\n{0:N0} Gems";
        [SerializeField] private string premiumLabelFormat = "Premium Box\n{0:N0} Gems";

        [Header("Behaviour")]
        [SerializeField] private bool disableWhenUnaffordable = true;

        private void OnEnable()
        {
            if (shop == null || wallet == null || boxState == null)
            {
                Debug.LogError("[BoxButtonLabels] Shop, Wallet or LootBoxState is not assigned.", this);
                return;
            }

            wallet.OnChanged += Refresh;
            boxState.OnChanged += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            if (wallet != null) wallet.OnChanged -= Refresh;
            if (boxState != null) boxState.OnChanged -= Refresh;
        }

        private void Refresh()
        {
            if (scrapButtonLabel != null) scrapButtonLabel.text = string.Format(scrapLabelFormat, shop.CurrentScrapPrice);
            if (gemButtonLabel != null) gemButtonLabel.text = string.Format(gemLabelFormat, shop.GemPrice);
            if (premiumButtonLabel != null) premiumButtonLabel.text = string.Format(premiumLabelFormat, shop.PremiumGemPrice);

            if (disableWhenUnaffordable)
            {
                if (scrapButton != null) scrapButton.interactable = shop.CanAffordScrapBox;
                if (gemButton != null) gemButton.interactable = shop.CanAffordGemBox;
                if (premiumButton != null) premiumButton.interactable = shop.CanAffordPremiumBox;
            }
        }
    }
}