using Scrapfall.Core;
using TMPro;
using UnityEngine;

namespace Scrapfall.LobbyUI
{
    /// <summary>
    /// Writes the player's Scrap and Gems into TMP texts that YOU place in the Canvas.
    /// This script creates nothing on screen - it only changes the .text of the
    /// texts you drag into its slots.
    ///
    /// It listens to the Wallet's OnChanged event, so the numbers update by
    /// themselves whenever currency changes.
    /// </summary>
    [AddComponentMenu("Scrapfall/UI/Currency Display")]
    public class CurrencyDisplay : MonoBehaviour
    {
        [Header("Data")]
        [Tooltip("The shared Wallet asset.")]
        [SerializeField] private Wallet wallet;

        [Header("Your TMP texts (drag them in)")]
        [Tooltip("TMP text that shows Scrap. Leave empty to not show Scrap.")]
        [SerializeField] private TMP_Text scrapText;

        [Tooltip("TMP text that shows Gems. Leave empty to not show Gems.")]
        [SerializeField] private TMP_Text gemsText;

        [Header("Wording")]
        [Tooltip("{0} = amount. ':N0' adds thousand separators, e.g. 1,000.")]
        [SerializeField] private string scrapFormat = "Scrap: {0:N0}";

        [Tooltip("{0} = amount. ':N0' adds thousand separators, e.g. 1,000.")]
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
