using UnityEngine;
using UnityEngine.InputSystem;

namespace Scrapfall.Gameplay
{
    // Moves the ship left and right inside the screen and fires automatically.
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerShip : MonoBehaviour
    {
        [SerializeField] private PlayerStats stats;
        [SerializeField] private Camera gameCamera;

        [Header("Movement")]
        [SerializeField] private InputActionReference moveAction; // Player/Move
        [SerializeField, Min(0f)] private float edgePadding = 0.5f;

        [Header("Shooting")]
        [SerializeField] private Bullet bulletPrefab;
        [SerializeField] private Transform firePoint;
        [SerializeField, Min(0.1f)] private float bulletSpeed = 14f;
        [SerializeField, Min(0f)] private float parallelSpacing = 0.25f; // gap between Extra Shot bullets
        [SerializeField, Range(0f, 45f)] private float spreadAngle = 12f; // angle between Spread Shot pairs

        private Rigidbody2D rb;
        private float moveInput;
        private float fireCooldown;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
        }

        private void OnEnable()
        {
            moveAction.action.Enable();
        }

        private void OnDisable()
        {
            moveAction.action.Disable();
        }

        private void Update()
        {
            // Only the x of the input is used, the ship can't move up or down.
            moveInput = moveAction.action.ReadValue<Vector2>().x;

            fireCooldown -= Time.deltaTime;
            if (fireCooldown <= 0f)
            {
                Fire();
                fireCooldown = 1f / stats.ShotsPerSecond;
            }
        }

        private void FixedUpdate()
        {
            float halfScreenWidth = gameCamera.orthographicSize * gameCamera.aspect;
            float cameraX = gameCamera.transform.position.x;

            Vector2 position = rb.position;
            position.x += moveInput * stats.MoveSpeed * Time.fixedDeltaTime;
            position.x = Mathf.Clamp(position.x, cameraX - halfScreenWidth + edgePadding, cameraX + halfScreenWidth - edgePadding);
            rb.MovePosition(position);
        }

        private void Fire()
        {
            // Side by side bullets, centred on the ship.
            int count = stats.BulletsPerShot;
            for (int i = 0; i < count; i++)
            {
                float offsetX = (i - (count - 1) / 2f) * parallelSpacing;
                SpawnBullet(firePoint.position + new Vector3(offsetX, 0f, 0f), 0f);
            }

            // Spread shot: one bullet angled left and one angled right per pair.
            for (int pair = 1; pair <= stats.SpreadPairs; pair++)
            {
                SpawnBullet(firePoint.position, spreadAngle * pair);
                SpawnBullet(firePoint.position, -spreadAngle * pair);
            }
        }

        private void SpawnBullet(Vector3 position, float angle)
        {
            Quaternion rotation = Quaternion.Euler(0f, 0f, angle);
            Bullet bullet = Instantiate(bulletPrefab, position, rotation);
            bullet.Launch(rotation * Vector3.up, bulletSpeed, BulletTeam.Player, stats.Damage, stats.Pierce);
        }
    }
}
