using UnityEngine;

namespace Scrapfall.Data
{
    public enum PriceScalingMode
    {
        Fixed,      // add the same amount every time  (100, 125, 150, ...)
        Percentage  // multiply every time               (100, 115, 132, ...)
    }

    // Box prices. The Scrap box gets more expensive after every Scrap purchase, the Gem box price is fixed.
    [CreateAssetMenu(fileName = "BoxPricing", menuName = "Scrapfall/Data/Box Pricing", order = 4)]
    public class BoxPricing : ScriptableObject
    {
        [Header("Scrap box")]
        [SerializeField, Min(0)] private int scrapStartPrice = 100;
        [SerializeField] private PriceScalingMode scalingMode = PriceScalingMode.Fixed;
        [SerializeField, Min(0)] private int fixedIncrease = 25;
        [SerializeField, Range(1f, 3f)] private float percentageMultiplier = 1.15f; // 1.15 = +15% per purchase

        [Header("Scrap price cap (optional)")]
        [SerializeField] private bool useMaxScrapPrice = false;
        [SerializeField, Min(0)] private int maxScrapPrice = 1000;

        [Header("Gem box")]
        [SerializeField, Min(0)] private int gemPrice = 300;

        public PriceScalingMode ScalingMode => scalingMode;
        public int GemPrice => gemPrice;

        public int GetScrapPrice(int scrapPurchasesMade)
        {
            return GetScrapPrice(scrapPurchasesMade, scalingMode);
        }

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
