using UnityEngine;

namespace Code.Weapon
{
    public class Missile : MonoBehaviour
    {
        public float speed = 10f;
        public float acceleration = 2f;
        public float rotationSpeed = 200f;
        public float maxSpeed = 10f;
        public int damage = 25;

        public bool playHitSound = true;

        [Header("追踪设定")]
        public float lockOnRange = 25f;         // 锁定范围（公开变量）
        private Transform targetTransform = null; // 目标敌人
        private bool isTracking = false;          // 是否启用追踪

        private Rigidbody2D rb;

        void Start()
        {
            rb = GetComponent<Rigidbody2D>();
            rb.velocity = transform.right * speed;

            // 仅当是 Torpedo 时才执行追踪锁定逻辑
            if (CompareTag("Torpedo"))
            {
                TryLockOnTarget();
            }
        }

        void TryLockOnTarget()
        {
            GameObject player = GameObject.FindGameObjectWithTag("userShip");
            if (player == null) return;

            Vector2 playerPosition = player.transform.position;
            GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

            float closestDistance = Mathf.Infinity;
            GameObject closestEnemy = null;

            foreach (GameObject enemy in enemies)
            {
                float distanceToPlayer = Vector2.Distance(enemy.transform.position, playerPosition);
                if (distanceToPlayer <= lockOnRange)
                {
                    float distanceToMissile = Vector2.Distance(enemy.transform.position, transform.position);
                    if (distanceToMissile < closestDistance)
                    {
                        closestDistance = distanceToMissile;
                        closestEnemy = enemy;
                    }
                }
            }

            if (closestEnemy != null)
            {
                targetTransform = closestEnemy.transform;
                isTracking = true;
            }
        }

        void Update()
        {
            if (isTracking && targetTransform != null)
            {
                Vector2 directionToTarget = ((Vector2)targetTransform.position - (Vector2)transform.position).normalized;
                float targetAngle = Mathf.Atan2(directionToTarget.y, directionToTarget.x) * Mathf.Rad2Deg - 90f;

                transform.rotation = Quaternion.RotateTowards(
                    transform.rotation,
                    Quaternion.Euler(0, 0, targetAngle),
                    rotationSpeed * Time.deltaTime
                );

                speed += acceleration * Time.deltaTime;
                rb.velocity = transform.up * speed;

                if (rb.velocity.magnitude > maxSpeed)
                {
                    rb.velocity = rb.velocity.normalized * maxSpeed;
                }
            }
            else
            {
                // 非追踪导弹沿原始方向飞行
                if (rb.velocity != Vector2.zero)
                {
                    float angle = Mathf.Atan2(rb.velocity.y, rb.velocity.x) * Mathf.Rad2Deg;
                    transform.rotation = Quaternion.Euler(0, 0, angle - 90);
                }
            }
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            bool hitSomething = other.CompareTag("Npc_Torpedo") || 
                                other.CompareTag("Enemy") || 
                                other.GetComponent<Obstacle.Obstacle>() != null;

            if (hitSomething)
            {
                if (playHitSound && SoundManager.instance != null)
                {
                    SoundManager.instance.PlaySoundHit();
                }

                Destroy(gameObject);
            }
        }


        void OnCollisionEnter2D(Collision2D other)
        {
            if (playHitSound && SoundManager.instance != null)
            {
                SoundManager.instance.PlaySoundHit();
            }

            Destroy(gameObject);
        }
    }
}
