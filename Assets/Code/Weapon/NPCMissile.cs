using UnityEngine;

namespace Code.Weapon
{
    public class NPCMissile : MonoBehaviour
    {
        public float speed;          // 初始速度
        public float acceleration;  // 加速度
        public float rotationSpeed; // 旋转速度
        public float maxSpeed;       // 最大速度
        public int damage;            // 伤害值
        public GameObject explosionPrefab; // 爆炸效果

        private Rigidbody2D rb;
        private Vector2 targetPosition;    // 目标位置
        private Transform playerTransform; // 玩家Transform引用
        private bool hasTarget = false;    // 是否已经设定目标方向
        private bool isTracking = true;    // 是否持续追踪玩家

        void Start()
        {
            rb = GetComponent<Rigidbody2D>();

            if (!hasTarget)
            {
                Debug.LogError("NPCMissile 没有正确设置目标位置！");
                Destroy(gameObject);
                return;
            }

            // 查找玩家飞船以持续追踪
            GameObject player = GameObject.FindGameObjectWithTag("userShip");
            if (player != null)
            {
                playerTransform = player.transform;
            }

            // 计算初始方向
            Vector2 direction = (targetPosition - (Vector2)transform.position).normalized;

            // 计算并设置初始旋转
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle - 90);

            // 初始速度：沿着 direction
            rb.velocity = direction * speed;
        }
        
        public void SetTargetPosition(Vector2 playerPos)
        {
            hasTarget = true;
            targetPosition = playerPos;
        }

        void Update()
        {
            // 如果设置了持续追踪并且找到了玩家
            if (isTracking && playerTransform != null)
            {
                // 更新目标位置为玩家当前位置
                targetPosition = playerTransform.position;
                
                // 计算朝向玩家的方向
                Vector2 directionToTarget = (targetPosition - (Vector2)transform.position).normalized;
                
                // 计算旋转角度
                float targetAngle = Mathf.Atan2(directionToTarget.y, directionToTarget.x) * Mathf.Rad2Deg - 90;
                
                // 平滑旋转导弹
                transform.rotation = Quaternion.RotateTowards(
                    transform.rotation, 
                    Quaternion.Euler(0, 0, targetAngle), 
                    rotationSpeed * Time.deltaTime
                );
                
                // 加速并更新速度，方向朝向旋转方向
                speed += acceleration * Time.deltaTime;
                rb.velocity = transform.up * speed;
                
                // 限制最大速度
                if (rb.velocity.magnitude > maxSpeed)
                {
                    rb.velocity = rb.velocity.normalized * maxSpeed;
                }
            }
            else
            {
                // 如果不追踪或没有找到玩家，导弹仍然会加速
                speed += acceleration * Time.deltaTime;
                rb.velocity = rb.velocity.normalized * speed;
                
                // 限制最大速度
                if (rb.velocity.magnitude > maxSpeed)
                {
                    rb.velocity = rb.velocity.normalized * maxSpeed;
                }
            }
        }
        
        void OnTriggerEnter2D(Collider2D other)
        {
            // 检测是否被玩家武器击中
            if (other.CompareTag("Missile") || other.CompareTag("Torpedo") || other.CompareTag("Bullet"))
            {
                // 如果被击中，直接爆炸
                Explode();
            }
    
            // 如果撞到玩家，执行伤害并爆炸
            if (other.CompareTag("userShip"))
            {
                other.GetComponent<Code.UserShip.UserShip>()?.TakeDamage(damage, Vector2.zero);
                SoundManager.instance.PlaySoundHit();
                Explode();
            }
    
            // 对陨石造成伤害
            else if (other.gameObject.GetComponent<Code.Obstacle.Obstacle>() != null)
            {
                var obstacle = other.gameObject.GetComponent<Code.Obstacle.Obstacle>();
                if (obstacle != null)
                {
                    obstacle.TakeDamage(damage);
                }
                SoundManager.instance.PlaySoundHit();
                // 导弹爆炸
                Explode();
            }
        }

        void Explode()
        {
            if (explosionPrefab != null)
            {
                Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            }
            Destroy(gameObject);
        }
    }
}