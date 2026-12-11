using System;
using UnityEngine;

namespace Scrapfall.Gameplay
{
    // Lives and shield. A hit takes a shield charge first, then a life.
    // The shield refills at the start of every wave.
    public class PlayerHealth : MonoBehaviour
    {
        [SerializeField] private PlayerStats stats;
        [SerializeField] private WaveSpawner waveSpawner;

        [Header("After a hit")]
        [SerializeField, Min(0f)] private float invulnerableTime = 1.5f;
        [SerializeField] private SpriteRenderer shipSprite;
        [SerializeField, Min(0.02f)] private float flashInterval = 0.1f;

        public event Action Changed;
        public event Action Died;

        public int Lives { get; private set; }
        public int ShieldHits { get; private set; }

        private float invulnerableTimer;
        private bool isDead;

        private void OnEnable()
        {
            waveSpawner.WaveStarted += RefillShield;
        }

        private void OnDisable()
        {
            waveSpawner.WaveStarted -= RefillShield;
        }

        private void Start()
        {
            Lives = stats.Lives;
            ShieldHits = stats.ShieldHitsPerWave;
            Changed?.Invoke();
        }

        private void RefillShield(int wave)
        {
            ShieldHits = stats.ShieldHitsPerWave;
            Changed?.Invoke();
        }

        public void TakeHit()
        {
            if (isDead || invulnerableTimer > 0f) return;

            if (ShieldHits > 0) ShieldHits--;
            else Lives--;
            Changed?.Invoke();

            if (Lives <= 0)
            {
                isDead = true;
                Died?.Invoke();
                gameObject.SetActive(false);
                return;
            }

            invulnerableTimer = invulnerableTime;
        }

        private void Update()
        {
            if (invulnerableTimer <= 0f) return;

            invulnerableTimer -= Time.deltaTime;

            // Blink while invulnerable, and always end up visible.
            bool visible = invulnerableTimer <= 0f || Mathf.FloorToInt(invulnerableTimer / flashInterval) % 2 == 0;
            shipSprite.enabled = visible;
        }
    }
}
