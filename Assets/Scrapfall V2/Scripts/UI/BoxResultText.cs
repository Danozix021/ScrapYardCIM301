using Scrapfall.Core;
using TMPro;
using UnityEngine;

namespace Scrapfall.LobbyUI
{
    /// <summary>
    /// Writes what came out of the last box into a TMP text YOU place in the Canvas,
    /// e.g. "NEW! Fire Rate Up (Common) - Level 1/5".
    /// The rarity name is coloured with that rarity's colour (TMP rich text).
    ///
    /// It listens to the LootBoxShop's BoxOpened and PurchaseFailed events,
    /// so the shop doesn't know this text exists.
    ///
    /// Wording uses tags that get replaced:
    ///   {item} item name, {rarity} coloured rarity name, {level} new level,
    ///   {max} max level, {refund} Scrap refunded, {pity} the pity tag (or nothing)
    /// </summary>
    [AddComponentMenu("Scrapfall/UI/Box Result Text")]
    public class BoxResultText : MonoBehaviour
    {
        [Header("Data")]
        [Tooltip("The LootBoxShop in this scene (on your Economy object).")]
        [SerializeField] private LootBoxShop shop;

        [Tooltip("Shared Inventory asset - only used to show the max level ({max}).")]
        [SerializeField] private Inventory inventory;

        [Header("Your TMP text (drag it in)")]
        [SerializeField] private TMP_Text resultText;

        [Header("Wording")]
        [Tooltip("Shown before the first box is opened.")]
        [SerializeField] private string startMessage = "Buy a box!";

        [Tooltip("First copy of an item.")]
        [SerializeField] private string newItemFormat = "NEW! {item} ({rarity}) - Level {level}/{max}{pity}";

        [Tooltip("Duplicate that levelled the item up.")]
        [SerializeField] private string levelUpFormat = "{item} ({rarity}) - Level up! {level}/{max}{pity}";

        [Tooltip("Duplicate of an item that was already max level.")]
        [SerializeField] private string maxedFormat = "{item} ({rarity}) is MAX level - refunded {refund} Scrap{pity}";

        [Tooltip("Added where {pity} is written, only when pity forced the result.")]
        [SerializeField] private string pityTag = "  [PITY]";

        [Header("Failed purchases")]
        [Tooltip("If on, 'not enough Scrap' etc. is shown in the text.")]
        [SerializeField] private bool showFailures = true;

        [Tooltip("Colour of failure messages.")]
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
