using UnityEngine;

namespace Scrapfall.Data
{
    /// <summary>How the Scrap box price grows after each Scrap purchase.</summary>
    public enum PriceScalingMode
    {
        Fixed,      // add the same amount every time  (100, 125, 150, ...)
        Percentage  // multiply every time               (100, 115, 132, ...)
    }

    /// <summary>
    /// Prices of the loot boxes.
    /// - Scrap box: gets more expensive after every Scrap purchase (a "Scrap sink").
    /// - Gem box: fixed price, and buying it never changes the Scrap price.
    /// This asset only holds the rules + the formula. The number of boxes the
    /// player has bought is saved elsewhere (step 2) and passed in.
    /// </summary>
    [CreateAssetMenu(fileName = "BoxPricing", menuName = "Scrapfall/Data/Box Pricing", order = 4)]
    public class BoxPricing : ScriptableObject
    {
        [Header("Scrap box")]
        [Tooltip("Price of the very first Scrap box.")]
        [SerializeField, Min(0)] private int scrapStartPrice = 100;

        [Tooltip("Fixed = add a flat amount per purchase. Percentage = multiply per purchase.")]
        [SerializeField] private PriceScalingMode scalingMode = PriceScalingMode.Fixed;

        [Tooltip("FIXED mode: Scrap added to the price after each Scrap purchase.")]
        [SerializeField, Min(0)] private int fixedIncrease = 25;

        [Tooltip("PERCENTAGE mode: price is multiplied by this after each Scrap purchase " +
                 "and rounded to a whole number. 1.15 = +15%.")]
        [SerializeField, Range(1f, 3f)] private float percentageMultiplier = 1.15f;

        [Header("Scrap price cap (optional)")]
        [Tooltip("If on, the Scrap box price never goes above Max Scrap Price.")]
        [SerializeField] private bool useMaxScrapPrice = false;

        [Tooltip("Highest Scrap price when the cap is on.")]
        [SerializeField, Min(0)] private int maxScrapPrice = 1000;

        [Header("Gem box")]
        [Tooltip("Gem box price. Never increases.")]
        [SerializeField, Min(0)] private int gemPrice = 300;

        public PriceScalingMode ScalingMode => scalingMode;
        public int GemPrice => gemPrice;

        /// <summary>
        /// Scrap price of the NEXT box, using the mode picked in the Inspector.
        /// scrapPurchasesMade = how many Scrap boxes were already bought (0 = first box).
        /// </summary>
        public int GetScrapPrice(int scrapPurchasesMade)
        {
            return GetScrapPrice(scrapPurchasesMade, scalingMode);
        }

        /// <summary>
        /// Same as above but with a chosen mode. The testing tool uses this to
        /// export both modes side by side without changing the asset.
        /// </summary>
        public int GetScrapPrice(int scrapPurchasesMade, PriceScalingMode mode)
        {
            int purchases = Mathf.Max(0, scrapPurchasesMade);

            // We use 'long' so the price can't overflow while it is growing.
            long price = scrapStartPrice;

            for (int i = 0; i < purchases; i++)
            {
                if (mode == PriceScalingMode.Fixed)
                {
                    price += fixedIncrease;
                }
                else
                {
                    // Round after every step, like a real shop would show it:
                    // 100 -> 115 -> 132 -> 152 ...
                    price = (long)System.Math.Round(price * (double)percentageMultiplier,
                                                    System.MidpointRounding.AwayFromZero);
                }

                // Stop early once the cap is reached (or the number gets silly big).
                if (useMaxScrapPrice && price >= maxScrapPrice) { price = maxScrapPrice; break; }
                if (price >= int.MaxValue) { price = int.MaxValue; break; }
            }

            if (useMaxScrapPrice)
            {
                price = System.Math.Min(price, maxScrapPrice);
            }
            return (int)price;
        }
    }
}
