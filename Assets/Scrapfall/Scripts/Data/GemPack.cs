using System.Globalization;
using UnityEngine;

namespace Scrapfall.Data
{
    /// <summary>
    /// One pack in the MOCK Gem store (TEST ONLY - no real money).
    /// Stores the base Gems and a bonus %, so the UI can show
    /// "1,000 + 100 bonus" separately, like real mobile stores do.
    /// </summary>
    [CreateAssetMenu(fileName = "GemPack_New", menuName = "Scrapfall/Data/Gem Pack", order = 5)]
    public class GemPack : ScriptableObject
    {
        // Percent -> fraction (10% -> 0.10). Named so it's clear it's not a balancing value.
        private const float PercentToFraction = 0.01f;

        [Header("Display")]
        [Tooltip("Name shown in the store, e.g. 'Meteor'.")]
        [SerializeField] private string packName = "Spark";

        [Tooltip("Optional icon for the store button.")]
        [SerializeField] private Sprite icon;

        [Tooltip("FAKE price shown in the test store, in US dollars. Nothing is ever charged.")]
        [SerializeField, Min(0f)] private float displayPriceUsd = 0.99f;

        [Header("Gems")]
        [Tooltip("Gems before the bonus.")]
        [SerializeField, Min(0)] private int baseGems = 100;

        [Tooltip("Extra Gems in % of the base amount. 10 = +10%.")]
        [SerializeField, Range(0f, 100f)] private float bonusPercent = 0f;

        public string PackName => packName;
        public Sprite Icon => icon;
        public float DisplayPriceUsd => displayPriceUsd;
        public int BaseGems => baseGems;
        public float BonusPercent => bonusPercent;

        /// <summary>Bonus Gems on top of the base amount (rounded).</summary>
        public int BonusGems => Mathf.RoundToInt(baseGems * bonusPercent * PercentToFraction);

        /// <summary>What the player actually receives.</summary>
        public int TotalGems => baseGems + BonusGems;

        /// <summary>Price as text, e.g. "$4.99". Invariant culture so it's always a dot, never a comma.</summary>
        public string PriceLabel => "$" + displayPriceUsd.ToString("0.00", CultureInfo.InvariantCulture);

        /// <summary>Value for money - handy for your economy documentation.</summary>
        public float GemsPerDollar => displayPriceUsd > 0f ? TotalGems / displayPriceUsd : 0f;
    }
}
