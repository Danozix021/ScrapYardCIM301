using System;
using Scrapfall.Core;
using Scrapfall.Data;
using UnityEngine;

namespace Scrapfall.Gameplay
{
    // Counts kills and Scrap for one run. When the player dies it stops the waves
    // and puts the run's Scrap into the Wallet (the SaveSystem then saves it).
    public class RunManager : MonoBehaviour
    {
        [SerializeField] private WaveSettings settings;
        [SerializeField] private Wallet wallet;
        [SerializeField] private WaveSpawner spawner;
        [SerializeField] private PlayerHealth playerHealth;
        [SerializeField] private PlayerStats playerStats;

        public event Action Changed;
        public event Action RunEnded;

        public int ScrapThisRun { get; private set; }
        public int Kills { get; private set; }
        public int WaveReached => spawner.CurrentWave;

        private bool runOver;

        private void OnEnable()
        {
            spawner.EnemyKilled += OnEnemyKilled;
            playerHealth.Died += EndRun;
        }

        private void OnDisable()
        {
            spawner.EnemyKilled -= OnEnemyKilled;
            playerHealth.Died -= EndRun;
        }

        private void OnEnemyKilled(Enemy enemy)
        {
            // Bullets still flying after the player died don't count any more.
            if (runOver) return;

            Kills++;

            // Scrap = wave value x enemy type multiplier x Scrap Magnet bonus.
            // The next wave only starts when every enemy is gone, so CurrentWave is the enemy's wave.
            float scrap = settings.GetScrapPerKill(spawner.CurrentWave) * enemy.ScrapMultiplier * playerStats.ScrapMultiplier;
            ScrapThisRun += Mathf.RoundToInt(scrap);
            Changed?.Invoke();
        }

        private void EndRun()
        {
            // Never pay out the same run twice.
            if (runOver) return;
            runOver = true;

            spawner.StopSpawning();
            wallet.Add(CurrencyType.Scrap, ScrapThisRun);

            Debug.Log($"[RunManager] Run over: wave {WaveReached}, {Kills} kills, {ScrapThisRun} Scrap.", this);
            RunEnded?.Invoke();
        }
    }
}
