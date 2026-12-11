using UnityEngine;

namespace Scrapfall.Gameplay
{
    // Flies down to a random height near the top of the screen, stops,
    // then sways side to side. Used by the Shooter.
    [RequireComponent(typeof(Enemy))]
    public class EnemyHover : MonoBehaviour
    {
        [Header("Stop height (0 = bottom of screen, 1 = top)")]
        [SerializeField, Range(0f, 1f)] private float minStopHeight = 0.6f;
        [SerializeField, Range(0f, 1f)] private float maxStopHeight = 0.85f;

        [Header("Sway")]
        [SerializeField, Min(0f)] private float swayDistance = 1.5f;
        [SerializeField, Min(0f)] private float swaySpeed = 1f;
        [SerializeField, Min(0f)] private float edgePadding = 0.6f;

        // EnemyGun waits for this before shooting.
        public bool InPosition { get; private set; }

        private Enemy enemy;
        private Rigidbody2D rb;
        private float stopY;
        private float centreX;
        private float swayTime;

        private void Awake()
        {
            enemy = GetComponent<Enemy>();
            rb = GetComponent<Rigidbody2D>();
        }

        private void Start()
        {
            Rect screen = enemy.ScreenArea;
            stopY = screen.yMin + screen.height * Random.Range(minStopHeight, maxStopHeight);
        }

        private void FixedUpdate()
        {
            if (!InPosition)
            {
                rb.linearVelocity = Vector2.down * enemy.Speed;
                if (rb.position.y <= stopY) StopHere();
                return;
            }

            swayTime += Time.fixedDeltaTime;
            Vector2 target = new Vector2(centreX + Mathf.Sin(swayTime * swaySpeed) * swayDistance, stopY);

            // MoveTowards so it glides over if it had to shift away from the screen edge.
            rb.MovePosition(Vector2.MoveTowards(rb.position, target, enemy.Speed * Time.fixedDeltaTime));
        }

        private void StopHere()
        {
            InPosition = true;
            rb.linearVelocity = Vector2.zero;

            // Pick a sway centre that keeps the whole sway on screen.
            Rect screen = enemy.ScreenArea;
            float left = screen.xMin + edgePadding + swayDistance;
            float right = screen.xMax - edgePadding - swayDistance;
            centreX = Mathf.Clamp(rb.position.x, left, right);
        }
    }
}
