using Scrapfall.Core;
using TMPro;
using UnityEngine;

namespace Scrapfall.LobbyUI
{
    public class OwnedItemsDisplay : MonoBehaviour
    {
        [SerializeField] private Inventory inventory;
        [SerializeField] private TMP_Text listText;
        [SerializeField] private string emptyMessage = "No items yet.\nOpen a box!";

        private void OnEnable()
        {
            inventory.OnChanged += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            inventory.OnChanged -= Refresh;
        }

        private void Refresh()
        {
            var owned = inventory.GetOwnedItems();
            if (owned.Count == 0)
            {
                listText.text = emptyMessage;
                return;
            }

            string text = "";
            foreach (OwnedItem item in owned)
            {
                string colour = ColorUtility.ToHtmlStringRGB(item.Item.Rarity.Color);
                string max = item.Level >= inventory.MaxLevel ? "  MAX" : "";
                text += $"<color=#{colour}>{item.Item.DisplayName}</color>  Lv {item.Level}/{inventory.MaxLevel}{max}\n";
            }
            listText.text = text;
        }
    }
}