using Scrapfall.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Scrapfall.LobbyUI
{
    /// <summary>
    /// OPTIONAL helper for the two buy buttons YOU place in the Canvas.
    /// - Writes the current price onto each button's TMP label.
    /// - Greys a button out (interactable = false) when the player can't afford it.
    ///
    /// It does NOT handle clicks. The buttons' OnClick (set in the Inspector) calls
    /// LootBoxShop.BuyWithScrap / BuyWithGems directly. So you can delete this
    /// script and the buttons still work - they just won't show prices.
    /// </summary>
    [AddComponentMenu("Scrapfall/UI/Box Button Labels")]
    public class BoxButtonLabels : MonoBehaviour
    {
        [Header("Data")]
        [Tooltip("The LootBoxShop in this scene (on your Economy object). Used to read prices.")]
        [SerializeField] private LootBoxShop shop;

        [Tooltip("Shared Wallet asset - we refresh when currency changes.")]
        [SerializeField] private Wallet wallet;

        [Tooltip("Shared LootBoxState asset - we refresh when the Scrap price changes.")]
        [SerializeField] private LootBoxState boxState;

        [Header("Scrap box button (drag in)")]
        [SerializeField] private Button scrapButton;
        [Tooltip("The TMP text inside the Scrap button.")]
        [SerializeField] private TMP_Text scrapButtonLabel;

        [Header("Gem box button (drag in)")]
        [SerializeField] private Button gemButton;
        [Tooltip("The TMP text inside the Gem button.")]
        [SerializeField] private TMP_Text gemButtonLabel;

        [Header("Wording")]
        [Tooltip("{0} = current Scrap price.")]
        [SerializeField] private string scrapLabelFormat = "Buy Box\n{0:N0} Scrap";

        [Tooltip("{0} = Gem price.")]
        [SerializeField] private string gemLabelFormat = "Buy Box\n{0:N0} Gems";

        [Header("Behaviour")]
        [Tooltip("If on, a button is greyed out when the player can't afford it.")]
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
