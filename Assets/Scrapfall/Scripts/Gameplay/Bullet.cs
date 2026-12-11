using UnityEngine;

namespace Scrapfall.Gameplay
{
    public enum BulletTeam { Player, Enemy }

    // One bullet script for the player, the drones and the enemies.
    // Whoever fires it calls Launch().
    [RequireComponent(typeof(Rigidbody2D))]
    public class Bullet : MonoBehaviour
    {
        [SerializeField, Min(0.1f)] private float lifetime = 3f;

        private BulletTeam team;
        private int damage;
        private int hitsLeft;

        public void Launch(Vector2 direction, float speed, BulletTeam bulletTeam, int bulletDamage = 1, int pierce = 0)
        {
            GetComponent<Rigidbody2D>().linearVelocity = direction.normalized * speed;
            team = bulletTeam;
            damage = bulletDamage;
            hitsLeft = 1 + pierce; // pierce = how many extra enemies it goes through
            Destroy(gameObject, lifetime);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            // Destroy() only happens at the end of the frame, so a used up
            // bullet could still hit something else in the same physics step.
            if (hitsLeft <= 0) return;

            if (team == BulletTeam.Player)
            {
                Enemy enemy = other.GetComponentInParent<Enemy>();
                if (enemy == null) return;
                enemy.TakeDamage(damage);
            }
            else
            {
                PlayerHealth player = other.GetComponentInParent<PlayerHealth>();
                if (player == null) return;
                player.TakeHit();
            }

            hitsLeft--;
            if (hitsLeft <= 0) Destroy(gameObject);
        }
    }
}
