using UnityEngine;
using Code.Mission;
using Code.Weapon;

namespace Code.Obstacle
{
    public class Obstacle : MonoBehaviour
    {
        // 基本属性
        public int maxHealth = 100;
        public int currentHealth;
        public int resourceValue = 1;
        public int collisionDamage = 10;
        
        // 物理模拟属性
        public float bounceForce = 2.5f;  // 碰撞反弹力
        public bool isStationary = false; // 是否为静止陨石
        public float detectionRadius = 1f; // 碰撞检测半径（可根据碰撞器大小自动计算）
        
        private Rigidbody2D rb;
        private Collider2D myCollider;
        private float lastCollisionTime = 0f; // 记录上次碰撞时间，避免短时间内多次碰撞

        void Start()
        {
            currentHealth = maxHealth;
            
            // 获取组件
            rb = GetComponent<Rigidbody2D>();
            myCollider = GetComponent<Collider2D>();
            
            if (rb == null)
            {
                rb = gameObject.AddComponent<Rigidbody2D>();
            }
            
            // 设置物理属性
            rb.gravityScale = 0;
            
            // 根据是否静止设置刚体类型
            if (isStationary)
            {
                rb.bodyType = RigidbodyType2D.Kinematic;
                rb.mass = 10; // 静止陨石质量大
            }
            else
            {
                rb.bodyType = RigidbodyType2D.Dynamic;
                rb.drag = 0.1f;
                rb.angularDrag = 0.05f;
            }
            
            // 自动计算检测半径
            if (myCollider != null)
            {
                if (myCollider is CircleCollider2D)
                {
                    detectionRadius = ((CircleCollider2D)myCollider).radius * transform.localScale.x;
                }
                else
                {
                    // 对于非圆形碰撞器，使用碰撞器边界的最大尺寸
                    Bounds bounds = myCollider.bounds;
                    detectionRadius = Mathf.Max(bounds.extents.x, bounds.extents.y);
                }
            }
        }
        
        void Update()
        {
            // 如果是移动的陨石，每帧检测与其他陨石的碰撞
            if (!isStationary && rb != null && rb.bodyType == RigidbodyType2D.Dynamic)
            {
                CheckAsteroidCollisions();
            }
        }

        // 检测与其他陨石的碰撞（因为全是触发器，需要手动检测）
        private void CheckAsteroidCollisions()
        {
            // 避免频繁检测，可以根据需要调整频率
            if (Time.time - lastCollisionTime < 0.2f) return;
            
            // 获取周围的所有陨石
            Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, detectionRadius * 1.5f);
            
            foreach (Collider2D other in colliders)
            {
                // 跳过自身
                if (other.gameObject == gameObject) continue;
                
                // 检查是否是陨石
                Obstacle otherAsteroid = other.GetComponent<Obstacle>();
                if (otherAsteroid != null)
                {
                    // 计算碰撞方向和距离
                    Vector2 direction = (transform.position - other.transform.position).normalized;
                    float distance = Vector2.Distance(transform.position, other.transform.position);
                    
                    // 检查是否足够近以触发碰撞
                    float collisionThreshold = detectionRadius + otherAsteroid.detectionRadius;
                    
                    if (distance < collisionThreshold * 0.8f) // 使用0.8作为容差
                    {
                        // 模拟碰撞效果
                        SimulateCollision(otherAsteroid, direction, distance);
                        lastCollisionTime = Time.time;
                    }
                }
            }
        }
        
        // 模拟物理碰撞
        private void SimulateCollision(Obstacle other, Vector2 direction, float distance)
        {
            // 只有移动的陨石之间才进行反弹
            if (isStationary) return;
            
            // 获取双方的刚体
            Rigidbody2D otherRb = other.GetComponent<Rigidbody2D>();
            
            if (rb != null && otherRb != null)
            {
                // 如果另一个是静止的，简单反弹
                if (other.isStationary)
                {
                    // 简单反弹（从静止物体弹开）
                    rb.velocity = Vector2.Reflect(rb.velocity, direction) * 0.8f;
                    
                    // 添加一些冲力以确保分离
                    rb.AddForce(direction * bounceForce, ForceMode2D.Impulse);
                    
                    // 添加随机旋转
                    rb.AddTorque(Random.Range(-5f, 5f), ForceMode2D.Impulse);
                    
                    // 碰撞造成一些伤害
                    TakeDamage(2);
                    
                    Debug.Log($"陨石与静止陨石碰撞，应用反弹");
                }
                else
                {
                    // 两个移动陨石之间的复杂碰撞（动量守恒）
                    Vector2 relativeVelocity = rb.velocity - otherRb.velocity;
                    
                    // 计算冲量
                    float mass1 = rb.mass;
                    float mass2 = otherRb.mass;
                    float totalMass = mass1 + mass2;
                    
                    // 简化的弹性碰撞
                    Vector2 force = direction * Vector2.Dot(relativeVelocity, direction) * 2 * mass1 * mass2 / totalMass;
                    
                    // 应用力
                    rb.AddForce(-force, ForceMode2D.Impulse);
                    
                    // 确保实际有一些反弹（防止速度太小）
                    if (rb.velocity.magnitude < 1f)
                    {
                        rb.AddForce(direction * bounceForce * 0.5f, ForceMode2D.Impulse);
                    }
                    
                    // 损失一些动能
                    rb.velocity *= 0.9f;
                    
                    // 添加随机旋转
                    rb.AddTorque(Random.Range(-3f, 3f), ForceMode2D.Impulse);
                    
                    // 碰撞造成一些伤害
                    TakeDamage(1);
                    
                    Debug.Log($"陨石与移动陨石碰撞，应用物理效果");
                }
                
                // 确保不会卡在一起 - 轻微的分离力
                if (distance < detectionRadius * 0.5f)
                {
                    rb.AddForce(direction * 0.5f, ForceMode2D.Impulse);
                }
            }
        }

        // 处理武器和飞船的触发器碰撞
        void OnTriggerEnter2D(Collider2D other)
        {
            // 处理武器碰撞
            bool isWeapon = other.CompareTag("Missile") || 
                          other.CompareTag("Torpedo") || 
                          other.CompareTag("Bullet") || 
                          other.CompareTag("Npc_Torpedo");
                          
            if (isWeapon)
            {
                HandleWeaponCollision(other);
            }
            
            // 处理与飞船的碰撞
            if (other.CompareTag("userShip"))
            {
                HandleShipCollision(other);
            }
            
            // 如果需要，处理与其他陨石的触发器碰撞（作为备选方法）
            if (other.GetComponent<Obstacle>() != null)
            {
                // 这里其实会通过Update方法中的CheckAsteroidCollisions来处理
                // 但如果需要可以在这里也添加碰撞逻辑
            }
        }
        
        // 处理武器碰撞
        private void HandleWeaponCollision(Collider2D weaponCollider)
        {
            int damage = 25; // 默认伤害
            
            // 尝试获取具体伤害值
            Missile playerMissile = weaponCollider.GetComponent<Missile>();
            if (playerMissile != null)
            {
                damage = playerMissile.damage;
            }
            
            NPCMissile npcMissile = weaponCollider.GetComponent<NPCMissile>();
            if (npcMissile != null)
            {
                damage = npcMissile.damage;
            }
            
            // 应用伤害
            TakeDamage(damage);
            
            // 销毁武器
            Destroy(weaponCollider.gameObject);
            
            Debug.Log($"陨石被武器{weaponCollider.name}击中，受到{damage}点伤害");
        }
        
        // 处理与飞船的碰撞
        private void HandleShipCollision(Collider2D shipCollider)
        {
            Code.UserShip.UserShip ship = shipCollider.GetComponent<Code.UserShip.UserShip>();
            if (ship != null)
            {
                Vector2 direction = (shipCollider.transform.position - transform.position).normalized;

                var invincible = false;
                var inv = ship.GetComponent<Code.ShipAbilities.ShipInvincibility>();
                if (inv != null && inv.IsInvincible())
                {
                    invincible = true;
                }

                if (!invincible)
                {
                    // 扣血并打印
                    ship.TakeDamage(collisionDamage, direction);
                    Debug.Log($"陨石与飞船碰撞，对飞船造成{collisionDamage}点伤害");
                }

                // 陨石受到反作用力伤害（照常）
                TakeDamage(20);
            }
        }


        public void TakeDamage(int damage)
        {
            currentHealth -= damage;
            if(currentHealth <= 0)
            {
                if (GameEventManager.Instance != null)
                {
                    GameEventManager.Instance.TriggerEvent(
                        new ResourceCollectedEventArgs(resourceValue)
                    );
                    Debug.Log($"陨石被摧毁，收集了 {resourceValue} 单位资源");
                }
                
                Destroy(gameObject);
            }
        }
        
        // 用于可视化碰撞检测范围（仅在编辑器中）
        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, detectionRadius);
        }
    }
}