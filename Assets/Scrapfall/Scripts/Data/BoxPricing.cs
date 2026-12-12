using UnityEngine;

namespace Scrapfall.Data
{
    public enum PriceScalingMode
    {
        Fixed,      // + fixedIncrease per Scrap box bought
        Percentage  // x percentageMultiplier per Scrap box bought
    }

    [CreateAssetMenu(fileName = "BoxPricing", menuName = "Scrapfall/Data/Box Pricing", order = 4)]
    public class BoxPricing : ScriptableObject
    {
        [Header("Scrap box")]
        [SerializeField, Min(0)] private int scrapStartPrice = 100;
        [SerializeField] private PriceScalingMode scalingMode = PriceScalingMode.Fixed;
        [SerializeField, Min(0)] private int fixedIncrease = 25;
        [SerializeField, Range(1f, 3f)] private float percentageMultiplier = 1.15f;

        [Header("Gem box")]
        [SerializeField, Min(0)] private int gemPrice = 300;
        [SerializeField, Min(0)] private int premiumGemPrice = 900;

        public int GemPrice => gemPrice;
        public int PremiumGemPrice => premiumGemPrice;

        public int GetScrapPrice(int scrapPurchasesMade)
        {
            int purchases = Mathf.Max(0, scrapPurchasesMade);

            // long so the price can't overflow before it's clamped to int.MaxValue.
            long price = scrapStartPrice;

            for (int i = 0; i < purchases; i++)
            {
                if (scalingMode == PriceScalingMode.Fixed)
                {
                    price += fixedIncrease;
                }
                else
                {
                    price = (long)System.Math.Round(price * (double)percentageMultiplier,
                                                    System.MidpointRounding.AwayFromZero);
                }

                if (price >= int.MaxValue) { price = int.MaxValue; break; }
            }

            return (int)price;
        }
    }
}
