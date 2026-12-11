using System.Collections.Generic;
using UnityEngine;

namespace Scrapfall.Gameplay
{
    // Spawns one drone per Orbiting Drone level, circles them around the ship
    // and makes them fire straight up. Drone bullets use the ship's Damage stat.
    public class DroneController : MonoBehaviour
    {
        [SerializeField] private PlayerStats stats;
        [SerializeField] private GameObject dronePrefab;
        [SerializeField] private Bullet bulletPrefab;

        [Header("Orbit")]
        [SerializeField, Min(0f)] private float orbitRadius = 1.2f;
        [SerializeField] private float orbitDegreesPerSecond = 90f;

        [Header("Shooting")]
        [SerializeField, Min(0.1f)] private float shotsPerSecond = 2f;
        [SerializeField, Min(0.1f)] private float bulletSpeed = 12f;

        private readonly List<Transform> drones = new List<Transform>();
        private float angle;
        private float fireTimer;

        private void Start()
        {
            for (int i = 0; i < stats.Drones; i++)
            {
                GameObject drone = Instantiate(dronePrefab, transform);
                drones.Add(drone.transform);
            }
        }

        private void Update()
        {
            if (drones.Count == 0) return;

            // Spread the drones evenly around the circle.
            angle += orbitDegreesPerSecond * Time.deltaTime;
            float gap = 360f / drones.Count;
            for (int i = 0; i < drones.Count; i++)
            {
                float radians = (angle + gap * i) * Mathf.Deg2Rad;
                drones[i].localPosition = new Vector3(Mathf.Cos(radians), Mathf.Sin(radians), 0f) * orbitRadius;
            }

            fireTimer -= Time.deltaTime;
            if (fireTimer > 0f) return;

            fireTimer = 1f / shotsPerSecond;
            foreach (Transform drone in drones)
            {
                Bullet bullet = Instantiate(bulletPrefab, drone.position, Quaternion.identity);
                bullet.Launch(Vector2.up, bulletSpeed, BulletTeam.Player, stats.Damage);
            }
        }
    }
}
