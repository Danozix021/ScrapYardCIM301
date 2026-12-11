using System;
using System.Collections;
using Scrapfall.Data;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Scrapfall.Gameplay
{
    // Spawns the waves above the screen using the numbers in the WaveSettings asset.
    // The next wave starts once every enemy of the current wave is killed or gone.
    public class WaveSpawner : MonoBehaviour
    {
        [SerializeField] private WaveSettings settings;
        [SerializeField] private Transform player;
        [SerializeField] private Camera gameCamera;

        [Header("Enemy prefabs")]
        [SerializeField] private Enemy diverPrefab;
        [SerializeField] private Enemy shooterPrefab;

        [Header("Spawn position")]
        [SerializeField, Min(0f)] private float spawnHeightAboveScreen = 1f;
        [SerializeField, Min(0f)] private float spawnEdgePadding = 0.6f;

        public event Action<int> WaveStarted;
        public event Action<Enemy> EnemyKilled;

        public int CurrentWave { get; private set; }

        private int enemiesAlive;
        private int shootersAlive;

        private void Start()
        {
            StartCoroutine(RunWaves());
        }

        public void StopSpawning()
        {
            StopAllCoroutines();
        }

        private IEnumerator RunWaves()
        {
            while (true)
            {
                CurrentWave++;
                WaveStarted?.Invoke(CurrentWave);

                int enemyCount = settings.GetEnemyCount(CurrentWave);
                float spawnInterval = settings.GetSpawnInterval(CurrentWave);
                for (int i = 0; i < enemyCount; i++)
                {
                    SpawnEnemy();
                    yield return new WaitForSeconds(spawnInterval);
                }

                yield return new WaitUntil(() => enemiesAlive == 0);
                yield return new WaitForSeconds(settings.TimeBetweenWaves);
            }
        }

        private void SpawnEnemy()
        {
            // GetShooterChance is 0 before the first Shooter wave.
            bool isShooter = shootersAlive < settings.MaxShootersAlive
                             && Random.value < settings.GetShooterChance(CurrentWave);
            Enemy prefab = isShooter ? shooterPrefab : diverPrefab;

            Rect screen = GetScreenArea();
            float x = Random.Range(screen.xMin + spawnEdgePadding, screen.xMax - spawnEdgePadding);
            Vector3 position = new Vector3(x, screen.yMax + spawnHeightAboveScreen, 0f);

            Enemy enemy = Instantiate(prefab, position, Quaternion.identity);
            enemy.Init(player, screen, settings.GetBonusHealth(CurrentWave), settings.GetSpeedMultiplier(CurrentWave));

            enemiesAlive++;
            if (isShooter) shootersAlive++;

            enemy.Died += (deadEnemy, killedByPlayer) =>
            {
                enemiesAlive--;
                if (isShooter) shootersAlive--;
                if (killedByPlayer) EnemyKilled?.Invoke(deadEnemy);
            };
        }

        // The part of the world the camera can see.
        private Rect GetScreenArea()
        {
            float height = gameCamera.orthographicSize * 2f;
            float width = height * gameCamera.aspect;
            Vector3 centre = gameCamera.transform.position;
            return new Rect(centre.x - width / 2f, centre.y - height / 2f, width, height);
        }
    }
}
