using Scrapfall.Core;
using TMPro;
using UnityEngine;

namespace Scrapfall.LobbyUI
{
    // Shows the player's Scrap and Gems.
    [AddComponentMenu("Scrapfall/UI/Currency Display")]
    public class CurrencyDisplay : MonoBehaviour
    {
        [Header("Data")]
        [SerializeField] private Wallet wallet;

        [Header("Your TMP texts (drag them in)")]
        [SerializeField] private TMP_Text scrapText;
        [SerializeField] private TMP_Text gemsText;

        [Header("Wording")]
        [SerializeField] private string scrapFormat = "Scrap: {0:N0}";
        [SerializeField] private string gemsFormat = "Gems: {0:N0}";

        // Start listening when this object is enabled, stop when disabled.
        // Unsubscribing matters: the Wallet asset outlives the scene, and would
        // otherwise try to call a destroyed object.
        private void OnEnable()
        {
            if (wallet == null)
            {
                Debug.LogError("[CurrencyDisplay] No Wallet assigned.", this);
                return;
            }
            wallet.OnChanged += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            if (wallet != null)
            {
                wallet.OnChanged -= Refresh;
            }
        }

        private void Refresh()
        {
            if (scrapText != null) scrapText.text = string.Format(scrapFormat, wallet.Scrap);
            if (gemsText != null) gemsText.text = string.Format(gemsFormat, wallet.Gems);
        }
    }
}
