using System;
using UnityEngine;

namespace Scrapfall.Gameplay
{
    // Shared enemy stuff: health, ramming the player and despawning.
    // How it moves or shoots comes from the other components on the prefab
    // (EnemyDiver, EnemyHover, EnemyGun).
    [RequireComponent(typeof(Rigidbody2D))]
    public class Enemy : MonoBehaviour
    {
        [Header("Stats on wave 1")]
        [SerializeField, Min(1)] private int maxHealth = 1;
        [SerializeField, Min(0f)] private float moveSpeed = 3f;
        [SerializeField, Min(0f)] private float scrapMultiplier = 1f; // 2 = worth double Scrap

        [Header("Despawn")]
        [SerializeField, Min(0f)] private float despawnDistanceBelowScreen = 1f;

        // The bool is true if the player killed it, false if it escaped or rammed the player.
        public event Action<Enemy, bool> Died;

        public Transform Player { get; private set; }
        public Rect ScreenArea { get; private set; }
        public float Speed { get; private set; }
        public float ScrapMultiplier => scrapMultiplier;

        private int health;
        private bool isDead;

        // Called by the WaveSpawner straight after spawning.
        public void Init(Transform player, Rect screenArea, int bonusHealth, float speedMultiplier)
        {
            Player = player;
            ScreenArea = screenArea;
            health = maxHealth + bonusHealth;
            Speed = moveSpeed * speedMultiplier;
        }

        public void TakeDamage(int amount)
        {
            if (isDead) return;

            health -= amount;
            if (health <= 0) Die(true);
        }

        private void Update()
        {
            if (transform.position.y < ScreenArea.yMin - despawnDistanceBelowScreen)
            {
                Die(false);
            }
        }

        // Ramming the player costs them a hit and destroys this enemy (no Scrap).
        private void OnTriggerEnter2D(Collider2D other)
        {
            PlayerHealth player = other.GetComponentInParent<PlayerHealth>();
            if (player == null || isDead) return;

            player.TakeHit();
            Die(false);
        }

        private void Die(bool killedByPlayer)
        {
            if (isDead) return;
            isDead = true;

            Died?.Invoke(this, killedByPlayer);
            Destroy(gameObject);
        }
    }
}
