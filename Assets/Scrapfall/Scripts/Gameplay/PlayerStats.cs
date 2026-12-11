using System.Collections.Generic;
using Scrapfall.Data;
using UnityEngine;

namespace Scrapfall.Gameplay
{
    // The ship's stats: base values from the Inspector + bonuses from items.
    // ItemEffectApplier adds the item bonuses, this script doesn't know about the Inventory.
    public class PlayerStats : MonoBehaviour
    {
        [Header("Base stats (no items)")]
        [SerializeField, Min(0f)] private float baseMoveSpeed = 8f;
        [SerializeField, Min(0.1f)] private float baseShotsPerSecond = 4f;
        [SerializeField, Min(1)] private int baseDamage = 1;
        [SerializeField, Min(1)] private int baseLives = 1;
        [SerializeField, Min(0)] private int baseShieldHits = 0;
        [SerializeField, Min(1)] private int baseBulletsPerShot = 1;
        [SerializeField, Min(0)] private int basePierce = 0;
        [SerializeField, Min(0)] private int baseSpreadPairs = 0;
        [SerializeField, Min(0)] private int baseDrones = 0;

        // Total item bonus for each stat.
        private readonly Dictionary<StatType, float> bonuses = new Dictionary<StatType, float>();

        public void AddBonus(StatType stat, float amount)
        {
            bonuses[stat] = GetBonus(stat) + amount;
        }

        private float GetBonus(StatType stat)
        {
            return bonuses.TryGetValue(stat, out float value) ? value : 0f;
        }

        private int GetWholeBonus(StatType stat)
        {
            return Mathf.RoundToInt(GetBonus(stat));
        }

        // Percent stats: a bonus of 10 means +10%.
        public float MoveSpeed => baseMoveSpeed * (1f + GetBonus(StatType.MoveSpeed) / 100f);
        public float ShotsPerSecond => baseShotsPerSecond * (1f + GetBonus(StatType.FireRate) / 100f);
        public float ScrapMultiplier => 1f + GetBonus(StatType.ScrapGain) / 100f;

        // Whole number stats: a bonus of 1 means +1.
        public int Damage => baseDamage + GetWholeBonus(StatType.Damage);
        public int Lives => baseLives + GetWholeBonus(StatType.ExtraLife);
        public int ShieldHitsPerWave => baseShieldHits + GetWholeBonus(StatType.Shield);
        public int BulletsPerShot => baseBulletsPerShot + GetWholeBonus(StatType.ExtraShot);
        public int Pierce => basePierce + GetWholeBonus(StatType.Piercing);
        public int SpreadPairs => baseSpreadPairs + GetWholeBonus(StatType.SpreadShot);
        public int Drones => baseDrones + GetWholeBonus(StatType.OrbitingDrone);
    }
}
