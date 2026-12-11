using UnityEngine;

namespace Scrapfall.Gameplay
{
    // Makes an enemy shoot at the player.
    // If it also has EnemyHover, it only starts shooting once it has stopped.
    [RequireComponent(typeof(Enemy))]
    public class EnemyGun : MonoBehaviour
    {
        [SerializeField] private Bullet bulletPrefab;
        [SerializeField] private Transform firePoint;

        [Header("Firing")]
        [SerializeField, Min(0.05f)] private float shotsPerSecond = 0.5f;
        // Random extra wait added to each shot so enemies don't all fire at once.
        [SerializeField, Min(0f)] private float randomExtraDelay = 0.5f;
        [SerializeField, Min(0f)] private float firstShotDelay = 0.75f;
        [SerializeField, Min(0.1f)] private float bulletSpeed = 6f;

        private Enemy enemy;
        private EnemyHover hover;
        private float timer;

        private void Awake()
        {
            enemy = GetComponent<Enemy>();
            hover = GetComponent<EnemyHover>(); // can be null
            timer = firstShotDelay;
        }

        private void Update()
        {
            if (hover != null && !hover.InPosition) return;

            timer -= Time.deltaTime;
            if (timer > 0f) return;

            Fire();
            timer = 1f / shotsPerSecond + Random.Range(0f, randomExtraDelay);
        }

        private void Fire()
        {
            Vector2 direction = enemy.Player.position - firePoint.position;
            Bullet bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
            bullet.Launch(direction, bulletSpeed, BulletTeam.Enemy);
        }
    }
}
