using Scrapfall.Core;
using TMPro;
using UnityEngine;

namespace Scrapfall.LobbyUI
{
    // Shows what came out of the last box.
    // Tags you can use in the texts: {item} {rarity} {level} {max} {refund} {pity}
    [AddComponentMenu("Scrapfall/UI/Box Result Text")]
    public class BoxResultText : MonoBehaviour
    {
        [Header("Data")]
        [SerializeField] private LootBoxShop shop;
        [SerializeField] private Inventory inventory;

        [Header("Your TMP text (drag it in)")]
        [SerializeField] private TMP_Text resultText;

        [Header("Wording")]
        [SerializeField] private string startMessage = "Buy a box!";
        [SerializeField] private string newItemFormat = "NEW! {item} ({rarity}) - Level {level}/{max}{pity}";
        [SerializeField] private string levelUpFormat = "{item} ({rarity}) - Level up! {level}/{max}{pity}";
        [SerializeField] private string maxedFormat = "{item} ({rarity}) is MAX level - refunded {refund} Scrap{pity}";
        [SerializeField] private string pityTag = "  [PITY]";

        [Header("Failed purchases")]
        [SerializeField] private bool showFailures = true;
        [SerializeField] private Color failureColor = new Color(1f, 0.4f, 0.4f);

        private void OnEnable()
        {
            if (shop == null)
            {
                Debug.LogError("[BoxResultText] No LootBoxShop assigned.", this);
                return;
            }
            shop.BoxOpened += ShowResult;
            shop.PurchaseFailed += ShowFailure;
        }

        private void OnDisable()
        {
            if (shop != null)
            {
                shop.BoxOpened -= ShowResult;
                shop.PurchaseFailed -= ShowFailure;
            }
        }

        private void Start()
        {
            SetText(startMessage);
        }

        private void ShowResult(BoxOpenResult result)
        {
            // Pick the sentence that matches what happened.
            string format;
            switch (result.ItemResult.Outcome)
            {
                case AddItemOutcome.NewItem:     format = newItemFormat; break;
                case AddItemOutcome.LevelledUp:  format = levelUpFormat; break;
                case AddItemOutcome.MaxedRefund: format = maxedFormat;   break;
                default: return; // Failed - the shop reports that through PurchaseFailed instead.
            }

            // <color=#RRGGBB>text</color> is TMP rich text: colours just the rarity name.
            string colourHex = ColorUtility.ToHtmlStringRGB(result.Roll.Rarity.Color);
            string colouredRarity = $"<color=#{colourHex}>{result.Roll.Rarity.DisplayName}</color>";
            string maxLevel = inventory != null ? inventory.MaxLevel.ToString() : "?";

            string message = format
                .Replace("{item}", result.Roll.Item.DisplayName)
                .Replace("{rarity}", colouredRarity)
                .Replace("{level}", result.ItemResult.NewLevel.ToString())
                .Replace("{max}", maxLevel)
                .Replace("{refund}", result.ItemResult.RefundScrap.ToString())
                .Replace("{pity}", result.Roll.WasPity ? pityTag : "");

            SetText(message);
        }

        private void ShowFailure(string reason)
        {
            if (!showFailures) return;
            string colourHex = ColorUtility.ToHtmlStringRGB(failureColor);
            SetText($"<color=#{colourHex}>{reason}</color>");
        }

        private void SetText(string message)
        {
            if (resultText != null)
            {
                resultText.text = message;
            }
        }
    }
}
