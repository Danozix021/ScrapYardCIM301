using UnityEngine;

namespace Scrapfall.Data
{
    // All the wave numbers in one asset: size, timing, enemy mix, scaling and Scrap.
    [CreateAssetMenu(fileName = "WaveSettings", menuName = "Scrapfall/Data/Wave Settings", order = 6)]
    public class WaveSettings : ScriptableObject
    {
        [Header("Wave size")]
        [SerializeField, Min(1)] private int enemiesPerWave = 10; // on wave 1
        [SerializeField, Min(0)] private int extraEnemiesPerWave = 2;
        [SerializeField, Min(1)] private int maxEnemiesPerWave = 60;

        [Header("Spawn timing (seconds)")]
        [SerializeField, Min(0.05f)] private float firstSpawnInterval = 1f;
        [SerializeField, Min(0f)] private float spawnIntervalReductionPerWave = 0.05f;
        [SerializeField, Min(0.05f)] private float minSpawnInterval = 0.3f;
        [SerializeField, Min(0f)] private float timeBetweenWaves = 2.5f;

        [Header("Enemy mix (Divers vs Shooters)")]
        [SerializeField, Min(1)] private int firstShooterWave = 2;
        [SerializeField, Range(0f, 1f)] private float shooterChanceAtStart = 0.15f;
        [SerializeField, Range(0f, 1f)] private float shooterChanceIncreasePerWave = 0.05f;
        [SerializeField, Range(0f, 1f)] private float maxShooterChance = 0.5f;
        [SerializeField, Min(0)] private int maxShootersAlive = 4;

        [Header("Enemy scaling")]
        [SerializeField, Min(0)] private int healthIncreaseEveryXWaves = 3; // 0 = never
        [SerializeField, Min(0)] private int healthPerStep = 1;
        [SerializeField, Min(0f)] private float speedIncreasePerWave = 0.04f; // 0.04 = +4% per wave
        [SerializeField, Min(1f)] private float maxSpeedMultiplier = 2f;

        [Header("Scrap rewards")]
        [SerializeField, Min(0)] private int baseScrapPerKill = 2; // on wave 1
        [SerializeField, Min(0)] private int extraScrapPerWave = 1;

        public float TimeBetweenWaves => timeBetweenWaves;
        public int MaxShootersAlive => maxShootersAlive;

        // Waves start at 1, so every formula uses (wave - 1) to make wave 1 the base value.
        private static int WavesAfterFirst(int wave)
        {
            return Mathf.Max(1, wave) - 1;
        }

        public int GetEnemyCount(int wave)
        {
            return Mathf.Min(enemiesPerWave + extraEnemiesPerWave * WavesAfterFirst(wave), maxEnemiesPerWave);
        }

        public float GetSpawnInterval(int wave)
        {
            return Mathf.Max(firstSpawnInterval - spawnIntervalReductionPerWave * WavesAfterFirst(wave), minSpawnInterval);
        }

        // Chance (0-1) that a spawn is a Shooter. 0 before the first Shooter wave.
        public float GetShooterChance(int wave)
        {
            if (wave < firstShooterWave) return 0f;
            float chance = shooterChanceAtStart + shooterChanceIncreasePerWave * (wave - firstShooterWave);
            return Mathf.Min(chance, maxShooterChance);
        }

        public int GetBonusHealth(int wave)
        {
            if (healthIncreaseEveryXWaves <= 0) return 0;
            return WavesAfterFirst(wave) / healthIncreaseEveryXWaves * healthPerStep;
        }

        // 1 = normal speed.
        public float GetSpeedMultiplier(int wave)
        {
            return Mathf.Min(1f + speedIncreasePerWave * WavesAfterFirst(wave), maxSpeedMultiplier);
        }

        public int GetScrapPerKill(int wave)
        {
            return baseScrapPerKill + extraScrapPerWave * WavesAfterFirst(wave);
        }

        // Scrap from killing every enemy in one wave (before items and enemy multipliers).
        public int GetScrapForFullWave(int wave)
        {
            return GetScrapPerKill(wave) * GetEnemyCount(wave);
        }

        // Scrap from clearing waves 1 to lastWave (before items and enemy multipliers).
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
