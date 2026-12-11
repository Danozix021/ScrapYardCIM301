using Scrapfall.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Scrapfall.LobbyUI
{
    // Writes the price on the two buy buttons and greys them out when you can't afford it.
    [AddComponentMenu("Scrapfall/UI/Box Button Labels")]
    public class BoxButtonLabels : MonoBehaviour
    {
        [Header("Data")]
        [SerializeField] private LootBoxShop shop;
        [SerializeField] private Wallet wallet;
        [SerializeField] private LootBoxState boxState;

        [Header("Scrap box button (drag in)")]
        [SerializeField] private Button scrapButton;
        [SerializeField] private TMP_Text scrapButtonLabel;

        [Header("Gem box button (drag in)")]
        [SerializeField] private Button gemButton;
        [SerializeField] private TMP_Text gemButtonLabel;

        [Header("Wording")]
        [SerializeField] private string scrapLabelFormat = "Buy Box\n{0:N0} Scrap";
        [SerializeField] private string gemLabelFormat = "Buy Box\n{0:N0} Gems";

        [Header("Behaviour")]
        [SerializeField] private bool disableWhenUnaffordable = true;

        private void OnEnable()
        {
            if (shop == null || wallet == null || boxState == null)
            {
                Debug.LogError("[BoxButtonLabels] Shop, Wallet or LootBoxState is not assigned.", this);
                return;
            }

            // Wallet changes when paying or getting a refund; LootBoxState changes when
            // the Scrap price goes up. Listening to both keeps the labels correct.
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

            if (disableWhenUnaffordable)
            {
                if (scrapButton != null) scrapButton.interactable = shop.CanAffordScrapBox;
                if (gemButton != null) gemButton.interactable = shop.CanAffordGemBox;
            }
        }
    }
}
