using Scrapfall.Data;
using TMPro;
using UnityEngine;

namespace Scrapfall.LobbyUI
{
    public class DropRatesDisplay : MonoBehaviour
    {
        [SerializeField] private DropTable dropTable;
        [SerializeField] private TMP_Text ratesText;
        [SerializeField] private string title = "Drop rates";

        private void Start()
        {
            string text = title;

            foreach (RarityWeight row in dropTable.RarityWeights)
            {
                if (row.rarity == null) continue;

                string colour = ColorUtility.ToHtmlStringRGB(row.rarity.Color);
                float chance = dropTable.GetChancePercent(row.rarity);
                text += $"\n<color=#{colour}>{row.rarity.DisplayName}</color>  {chance:0.#}%";
            }

            ratesText.text = text;
        }
    }
}