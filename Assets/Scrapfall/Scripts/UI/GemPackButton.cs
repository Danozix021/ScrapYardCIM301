using Scrapfall.Core;
using Scrapfall.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Scrapfall.LobbyUI
{
    [RequireComponent(typeof(Button))]
    public class GemPackButton : MonoBehaviour
    {
        [SerializeField] private GemPack pack;
        [SerializeField] private Wallet wallet;
        [SerializeField] private TMP_Text label;

        private void Awake()
        {
            GetComponent<Button>().onClick.AddListener(Buy);
        }

        private void Start()
        {
            string bonus = pack.BonusGems > 0 ? $"\n+{pack.BonusGems:N0} bonus" : "\n ";
            label.text = $"{pack.PackName}\n{pack.BaseGems:N0} Gems{bonus}\n{pack.PriceLabel}";
        }

        private void Buy()
        {
            wallet.Add(CurrencyType.Gems, pack.TotalGems);
        }
    }
}