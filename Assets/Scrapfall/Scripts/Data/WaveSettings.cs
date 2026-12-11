using UnityEngine;

namespace Scrapfall.Data
{
    /// <summary>
    /// Settings for enemy waves and how much Scrap they pay out.
    /// Right now it only holds the ECONOMY numbers. In step 5 (the shooter)
    /// we'll add gameplay numbers here too (enemy speed, spacing, etc.).
    /// Adding fields later won't break the asset - you just fill in the new ones.
    /// </summary>
    [CreateAssetMenu(fileName = "WaveSettings", menuName = "Scrapfall/Data/Wave Settings", order = 6)]
    public class WaveSettings : ScriptableObject
    {
        [Header("Wave size")]
        [Tooltip("How many enemies spawn in each wave.")]
        [SerializeField, Min(1)] private int enemiesPerWave = 10;

        [Header("Scrap rewards")]
        [Tooltip("Scrap per kill on wave 1.")]
        [SerializeField, Min(0)] private int baseScrapPerKill = 2;

        [Tooltip("Extra Scrap per kill added for every wave after the first.")]
        [SerializeField, Min(0)] private int extraScrapPerWave = 1;

        public int EnemiesPerWave => enemiesPerWave;
        public int BaseScrapPerKill => baseScrapPerKill;
        public int ExtraScrapPerWave => extraScrapPerWave;

        /// <summary>
        /// Scrap per kill = base + extraPerWave * (wave - 1).
        /// wave starts at 1.
        /// </summary>
        public int GetScrapPerKill(int wave)
        {
            int safeWave = Mathf.Max(1, wave);
            return baseScrapPerKill + extraScrapPerWave * (safeWave - 1);
        }

        /// <summary>Scrap from killing every enemy in one wave (before item bonuses).</summary>
        public int GetScrapForFullWave(int wave)
        {
            return GetScrapPerKill(wave) * enemiesPerWave;
        }

        /// <summary>Total Scrap from clearing waves 1..lastWave (before item bonuses).</summary>
        public int GetTotalScrapUpToWave(int lastWave)
        {
            int total = 0;
            for (int wave = 1; wave <= lastWave; wave++)
            {
                total += GetScrapForFullWave(wave);
            }
            return total;
        }
    }
}
