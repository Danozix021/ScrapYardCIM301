using UnityEngine;

namespace Scrapfall.Gameplay
{
    // Flies down and steers towards the player. Doesn't shoot.
    [RequireComponent(typeof(Enemy))]
    public class EnemyDiver : MonoBehaviour
    {
        [SerializeField, Range(0f, 1f)] private float homingStrength = 0.4f; // 0 = straight down
        // Stops steering when it gets this close above the player, so it can still be dodged.
        [SerializeField, Min(0f)] private float stopHomingDistance = 2.5f;

        private Enemy enemy;
        private Rigidbody2D rb;

        private void Awake()
        {
            enemy = GetComponent<Enemy>();
            rb = GetComponent<Rigidbody2D>();
        }

        private void FixedUpdate()
        {
            Vector2 direction = Vector2.down;
            Vector2 toPlayer = (Vector2)enemy.Player.position - rb.position;

            if (-toPlayer.y > stopHomingDistance)
            {
                float sideways = Mathf.Clamp(toPlayer.x, -1f, 1f) * homingStrength;
                direction = new Vector2(sideways, -1f).normalized;
            }

            rb.linearVelocity = direction * enemy.Speed;
        }
    }
}
