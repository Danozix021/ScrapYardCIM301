using System.Globalization;
using UnityEngine;

namespace Scrapfall.Data
{
    // One pack in the mock Gem store (test only, no real money).
    [CreateAssetMenu(fileName = "GemPack_New", menuName = "Scrapfall/Data/Gem Pack", order = 5)]
    public class GemPack : ScriptableObject
    {
        // Percent -> fraction (10% -> 0.10).
        private const float PercentToFraction = 0.01f;

        [Header("Display")]
        [SerializeField] private string packName = "Spark";
        [SerializeField, Min(0f)] private float displayPriceUsd = 0.99f;

        [Header("Gems")]
        [SerializeField, Min(0)] private int baseGems = 100;
        [SerializeField, Range(0f, 100f)] private float bonusPercent = 0f;

        public string PackName => packName;
        public int BaseGems => baseGems;

        public int BonusGems => Mathf.RoundToInt(baseGems * bonusPercent * PercentToFraction);

        public int TotalGems => baseGems + BonusGems;

        public string PriceLabel => "$" + displayPriceUsd.ToString("0.00", CultureInfo.InvariantCulture);
    }
}
