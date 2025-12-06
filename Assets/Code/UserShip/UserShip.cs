using System.Collections;
using System.Collections.Generic;
using Code.Weapon;
using UnityEngine;
using UnityEngine.SceneManagement;
using Code.ShipAbilities;

namespace Code.UserShip
{
    public class UserShip : MonoBehaviour
    {

        // 基础设置
        public float Speed = 5f;
        public float RotationSpeed = 200f;

        // 冲刺设置
        public float dashForce = 5f;
        public float dashDuration = 0.5f;
        public float MaxDashSpeed = 10f;
        public float dashCooldown = 3f;
        public KeyCode dashKey = KeyCode.Space;
        

        // 武器设置
        public float missileCooldown = 1f;
        public float torpedoCooldown = 3f;
        public GameObject missilePrefab;
        public GameObject torpedoPrefab;
        public float bulletCooldown = 0.2f;  // 子弹冷却时间
        public GameObject bulletPrefab;      // 子弹预制体
        public float lastBulletTime = -0.5f;  // 上次发射子弹的时间

        // 生命值设置
        public int maxDurability = 100;
        private int currentDurability;
        public HealthBar.HealthBar healthBar;
        public float borderBounceForce = 3f;
        public float meteorBounceForce;

        // 颜色设置
        public Color normalColor = Color.white; 
        public Color fullHealthColor = Color.green;
        public Color mediumHealthColor = Color.yellow;
        public Color lowHealthColor = Color.red;
        public float mediumHealthThreshold = 0.6f;
        public float lowHealthThreshold = 0.3f;

        // 组件引用
        public Transform AimPivot;
        private Rigidbody2D rb;
        private Camera mainCamera;
        private SpriteRenderer spriteRenderer;
        private ShipInvincibility invincibilityComponent;
        private LineRenderer lineRenderer;

        private Vector2 targetPosition;
        private bool isMoving = false;
        public bool isDashing = false;
        private float dashTimer = 0f;
        private Vector2 dashDirection;
        public float lastMissileTime = -1f;
        public float
            lastTorpedoTime = -1f;
        private float lastDashTime = -3f;
        private System.Func<Vector2, bool> borderCheckFunc;
        private Animator animator;


        void Start()
        {
            // 组件初始化
            InitializeComponents();

            // 初始化生命值
            InitializeHealth();
            
        }

        private void InitializeComponents()
        {
            rb = GetComponent<Rigidbody2D>();
            animator = GetComponent<Animator>();
            if (rb)
            {
                rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
                targetPosition = rb.position;
            }

            mainCamera = Camera.main;
            spriteRenderer = GetComponent<SpriteRenderer>();

            lineRenderer = GetComponent<LineRenderer>();
            if (lineRenderer)
            {
                lineRenderer.positionCount = 2;
                lineRenderer.startWidth = 0.1f;
                lineRenderer.endWidth = 0.1f;
                lineRenderer.useWorldSpace = true;
            }

            // 获取无敌组件
            invincibilityComponent = GetComponent<ShipInvincibility>();
        }

        private void InitializeHealth()
        {
            currentDurability = maxDurability;
            if (healthBar != null)
            {
                healthBar.SetMaxHealth(maxDurability);
            }
            UpdateShipColor();
        }

        
        void Update()
        {
            if (Time.timeScale == 0f)
                return;
            
            HandleInput();
            UpdateAiming();
            
            if (isMoving && lineRenderer != null)
            {
                UpdatePathLine();
            }
        }

        private void HandleInput()
        {
            // 右键设置目标位置
            if (Input.GetMouseButtonDown(1))
            {
                SetTargetPosition();
            }

            // 空格键冲刺
            if (Input.GetKeyDown(dashKey) && CanDash())
            {
                StartDash();
            }

            // 武器发射
            HandleWeaponInput();
        }

        private bool CanDash()
        {
            return Time.time - lastDashTime >= dashCooldown && !isDashing;
        }

        private void HandleWeaponInput()
        {
            if (Time.timeScale == 0f)
                return;
            
            if (Input.GetMouseButton(0) && Time.time - lastBulletTime >= bulletCooldown)
            {
                lastBulletTime = Time.time;
                GameObject newBullet = Instantiate(bulletPrefab);
                newBullet.transform.position = transform.position;
                newBullet.transform.rotation = AimPivot.rotation;
                Missile missile = newBullet.GetComponent<Missile>();
                if (missile != null)
                {
                    missile.playHitSound = false;
                }
            }

            if (Input.GetKeyDown(KeyCode.Q) && Time.time - lastMissileTime >= missileCooldown)
            {
                lastMissileTime = Time.time;
                GameObject newProjectile = Instantiate(missilePrefab);
                newProjectile.transform.position = transform.position;
                newProjectile.transform.rotation = AimPivot.rotation;
                
                Missile missile = newProjectile.GetComponent<Missile>();
                if (missile != null)
                {
                    missile.playHitSound = true;
                }
            }

            if (Input.GetKeyDown(KeyCode.W) && Time.time - lastTorpedoTime >= torpedoCooldown)
            {
                lastTorpedoTime = Time.time;
                GameObject newProjectile = Instantiate(torpedoPrefab);
                newProjectile.transform.position = transform.position;
                newProjectile.transform.rotation = AimPivot.rotation;
                
                Missile missile = newProjectile.GetComponent<Missile>();
                if (missile != null)
                {
                    missile.playHitSound = true;
                }
            }
        }

        private void UpdateAiming()
        {
            if (mainCamera == null || AimPivot == null) return;

            Vector3 mousePosition = Input.mousePosition;
            Vector3 mouseWorldPosition = mainCamera.ScreenToWorldPoint(mousePosition);
            mouseWorldPosition.z = 0;

            Vector3 direction = mouseWorldPosition - transform.position;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            AimPivot.rotation = Quaternion.Euler(0, 0, angle);
        }

        void FixedUpdate()
        {
            if (Time.timeScale == 0f)
                return;
            
            if (isMoving && !isDashing)
            {
                MoveToTarget();
            }

            if (isDashing)
            {
                UpdateDash();
            }
        }

        private void SetTargetPosition()
        {
            // 冲刺时不允许更改目标位置
            if (isDashing || mainCamera == null) return;

            // 获取鼠标在世界坐标中的位置
            Vector3 mouseScreenPosition = Input.mousePosition;
            Vector3 worldPosition = mainCamera.ScreenToWorldPoint(new Vector3(
                mouseScreenPosition.x,
                mouseScreenPosition.y,
                -mainCamera.transform.position.z
            ));
            worldPosition.z = 0;
            Vector2 targetPos = new Vector2(worldPosition.x, worldPosition.y);

            // 检查目标位置是否在边界内
            if (IsPositionInBorder(targetPos))
            {
                return; // 在边界内，不移动
            }

            // 更新目标位置并开始移动
            targetPosition = targetPos;
            isMoving = true;

            // 更新路径指示
            EnablePathLine();
        }

        private bool IsPositionInBorder(Vector2 position)
        {
            if (borderCheckFunc != null && borderCheckFunc(position))
            {
                Debug.Log("目标位置在边界内，拒绝移动");
                return true;
            }
            return false;
        }

        private void EnablePathLine()
        {
            if (lineRenderer != null)
            {
                lineRenderer.enabled = true;
                UpdatePathLine();
            }
        }

        private void UpdatePathLine()
        {
            if (lineRenderer != null && isMoving)
            {
                lineRenderer.SetPosition(0, transform.position);
                lineRenderer.SetPosition(1, targetPosition);
            }
        }

        private void MoveToTarget()
        {
            Vector2 direction = (targetPosition - rb.position).normalized;
            float distance = Vector2.Distance(rb.position, targetPosition);

            // 计算目标角度
            float targetAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;

            // 旋转飞船
            float newAngle = Mathf.MoveTowardsAngle(rb.rotation, targetAngle, RotationSpeed * Time.fixedDeltaTime);
            rb.MoveRotation(newAngle);

            // 计算下一帧会移动的距离
            float nextFrameDistance = Speed * Time.fixedDeltaTime;

            // 移动飞船
            if (distance > 0.1f)
            {
                // 在接近目标时实现平滑减速
                if (distance < 3f) // 当距离小于3个单位时开始减速
                {
                    // 根据距离计算速度，越接近目标速度越小
                    float speedMultiplier = Mathf.Clamp01(distance / 3f);
                    float adjustedSpeed = Speed * speedMultiplier;

                    // 使用调整后的速度移动
                    Vector2 newPosition = Vector2.MoveTowards(rb.position, targetPosition, adjustedSpeed * Time.fixedDeltaTime);
                    rb.MovePosition(newPosition);
                }
                else
                {
                    // 正常移动
                    Vector2 newPosition = Vector2.MoveTowards(rb.position, targetPosition, Speed * Time.fixedDeltaTime);
                    rb.MovePosition(newPosition);
                }

                UpdatePathLine();

                // 如果下一帧会超过目标点，直接到达
                if (distance <= nextFrameDistance)
                {
                    ArriveAtDestination();
                }
            }
            else
            {
                ArriveAtDestination();
            }
        }

        private void ArriveAtDestination()
        {
            isMoving = false;

            if (isDashing)
            {
                isDashing = false;
                dashTimer = 0;
                if (animator != null)
                {
                    animator.SetBool("isDashing", false);
                }
            }

            rb.velocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.MovePosition(targetPosition);
            

            if (lineRenderer != null)
            {
                lineRenderer.enabled = false; 
            }
            
            Debug.Log("已到达目标位置，完全停止");
        }


        private void StartDash()
        {
            lastDashTime = Time.time;
            isDashing = true;
            dashTimer = dashDuration;

            // 记录开始冲刺时的朝向作为冲刺方向
            dashDirection = transform.up;

            if (animator != null)
            {
                animator.SetBool("isDashing", true);
            }
        }

        private void UpdateDash()
        {
            if (dashTimer > 0)
            {
                // 先检查是否有目标位置，并且是否已经接近目标
                if (isMoving)
                {
                    float distanceToTarget = Vector2.Distance(rb.position, targetPosition);
                    float nextFrameDistance = rb.velocity.magnitude * Time.fixedDeltaTime;

                    if (distanceToTarget <= 0.5f || distanceToTarget <= nextFrameDistance)
                    {
                        isMoving = false;
                        isDashing = false;
                        dashTimer = 0;

                        rb.velocity = Vector2.zero;
                        rb.angularVelocity = 0f;
                        rb.Sleep();

                        rb.position = targetPosition;

                        if (lineRenderer != null)
                        {
                            lineRenderer.enabled = false;
                        }

                        // 恢复原始颜色
                        UpdateShipColor();
                        animator.SetBool("isDashing", false);
                        Debug.Log("已到达目标位置，强制停止所有移动");
                        return;
                    }
                }

                // 应用冲刺力
                rb.AddForce(dashDirection * dashForce * 50f, ForceMode2D.Force);

                dashTimer -= Time.fixedDeltaTime;

                // 限制最大速度
                if (rb.velocity.magnitude > MaxDashSpeed)
                {
                    rb.velocity = rb.velocity.normalized * MaxDashSpeed;
                }

                // 在冲刺过程中也更新路径线
                if (isMoving && lineRenderer != null)
                {
                    UpdatePathLine();
                }
            }
            else
            {
                // 冲刺结束
                isDashing = false;

                if (animator != null)
                {
                    animator.SetBool("isDashing", false);
                }
            }
        }

        private void EndDash()
        {
            isDashing = false;
            dashTimer = 0f;

            if (animator != null)
            {
                animator.SetBool("isDashing", false);
            }
        }


        public void TakeDamage(int damage, Vector2 collisionNormal, bool stopPath = false, float bounceForce = -1f)
        {

            // 添加以下无敌状态检查
            if (invincibilityComponent != null && invincibilityComponent.IsInvincible())
            {
                Debug.Log("无敌状态，忽略伤害");
                return;
            }
            // 如果没有指定反弹力度，默认使用边界反弹力度
            bounceForce = bounceForce < 0 ? borderBounceForce : bounceForce;

            // 减少生命值
            currentDurability = Mathf.Max(0, currentDurability - damage);
            ScreenShake.instance.TriggerShake();

            // 更新UI和颜色
            UpdateHealthUI();
            UpdateShipColor();
            StartCoroutine(FlashDamage());

            // 检查是否死亡
            if (currentDurability <= 0)
            {
                GameOver();
                return;
            }

            // 处理碰撞反弹
            HandleCollisionResponse(collisionNormal, stopPath, bounceForce);
        }
        
        private IEnumerator FlashDamage()
        {
            if (spriteRenderer == null) yield break;
    
            // 保存原始颜色
            Color originalColor = spriteRenderer.color;
    
            // 根据当前血量选择闪烁颜色
            Color flashColor;
            float healthPercentage = (float)currentDurability / maxDurability;
    
            // 闪烁参数
            int flashCount;
            float flashDuration;
    
            if (healthPercentage <= lowHealthThreshold)
            {
                // 低血量状态
                flashColor = lowHealthColor;
                flashCount = 1; 
                flashDuration = 0.08f; 
            }
            else if (healthPercentage <= mediumHealthThreshold)
            {
                // 中等血量状态
                flashColor = mediumHealthColor;
                flashCount = 2;
                flashDuration = 0.09f;
            }
            else
            {
                // 满血状态
                flashColor = fullHealthColor;
                flashCount = 3;
                flashDuration = 0.1f;
            }
    
            // 执行闪烁
            for (int i = 0; i < flashCount; i++)
            {
                // 切换到伤害颜色
                spriteRenderer.color = flashColor;
                yield return new WaitForSeconds(flashDuration);
        
                // 切换回原始颜色
                spriteRenderer.color = originalColor;
                yield return new WaitForSeconds(flashDuration);
            }
        }

        private void UpdateHealthUI()
        {
            if (healthBar != null)
            {
                healthBar.SetHealth(currentDurability);
            }
        }

        private void GameOver()
        {
            Debug.Log("飞船爆炸！游戏失败");
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        private void HandleCollisionResponse(Vector2 collisionNormal, bool stopPath, float bounceForce)
        {
            // 确保碰撞法线有效
            if (collisionNormal == Vector2.zero)
            {
                collisionNormal = rb != null && rb.velocity != Vector2.zero
                    ? -rb.velocity.normalized
                    : Vector2.up;
            }

            // 如果需要停止路径跟踪
            if (stopPath)
            {
                StopMovementAndDash();
            }

            if (rb != null)
            {
                // 计算反弹方向
                Vector2 reflectedVelocity = Vector2.Reflect(rb.velocity, collisionNormal);

                // 如果反射速度太小，使用碰撞法线方向
                if (reflectedVelocity.magnitude < 0.1f)
                {
                    reflectedVelocity = collisionNormal * 5f;
                }

                // 先减速，然后施加反弹力
                rb.velocity = reflectedVelocity * 0.5f;
                rb.AddForce(collisionNormal * bounceForce, ForceMode2D.Impulse);
            }
        }

        public void StopMovementAndDash()
        {
            // 停止移动路径
            isMoving = false;
            if (lineRenderer != null)
            {
                lineRenderer.enabled = false;
            }

            animator.SetBool("isDashing", false);

            // 停止冲刺
            isDashing = false;
            dashTimer = 0f;
            
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            
            // 处理陨石碰撞
            if (other.CompareTag("Meteorite"))
            {
                HandleMeteoriteCollision(other);
            }
        }
        
        void OnCollisionEnter2D(Collision2D collision)
        {
            string objectName = collision.gameObject.name.ToLower();
            string tagName = collision.gameObject.tag;
            
            Debug.Log($"飞船碰撞: {objectName}, 标签: {tagName}");
            
            // 检查是否是任何类型的导弹/武器
            bool isProjectile = objectName.Contains("missile") || 
                                objectName.Contains("torpedo") || 
                                objectName.Contains("bullet") ||
                                objectName.Contains("projectile") ||
                                (tagName != null && (
                                    tagName.Contains("missile") || 
                                    tagName.Contains("torpedo") || 
                                    tagName.Contains("bullet") ||
                                    tagName.Contains("projectile")
                                ));
            
            if (isProjectile)
            {
                // 尝试获取导弹组件
                Missile missile = collision.gameObject.GetComponent<Missile>();
                int damage = 25; // 默认伤害
                
                if (missile != null)
                {
                    damage = missile.damage;
                }
                
                // 获取碰撞法线
                Vector2 collisionNormal = collision.contacts[0].normal;
                
                // 应用伤害
                TakeDamage(damage, collisionNormal, true);
                
                // 销毁武器
                Destroy(collision.gameObject);
            }
            
            // 处理陨石碰撞保持不变
            if (collision.gameObject.CompareTag("Meteorite"))
            {
                HandleMeteoriteCollisionPhysics(collision);
            }
        }

        // 添加一个新方法处理物理碰撞的陨石
        private void HandleMeteoriteCollisionPhysics(Collision2D meteorite)
        {   
            // 添加null检查
            if (meteorite == null || meteorite.gameObject == null) return;

            // 无敌状态检查
            if (invincibilityComponent != null && invincibilityComponent.IsInvincible())
            {
                Debug.Log("无敌状态！穿过小行星");
                return;
            }
            
            // 获取碰撞法线
            Vector2 collisionNormal = meteorite.contacts[0].normal;
            
            // 强制结束冲刺状态
            if (isDashing)
            {
                EndDash();
            }
            
            // 应用伤害并反弹
            //TakeDamage(meteoriteDamage, collisionNormal, true, meteorBounceForce);
            HandleCollisionResponse(collisionNormal, true, meteorBounceForce);
            
            
            // 不要在这里销毁陨石，陨石应该自己处理自己的生命值
            // 而是给陨石造成伤害
            Code.Obstacle.Obstacle obstacleComponent = meteorite.gameObject.GetComponent<Code.Obstacle.Obstacle>();
            if (obstacleComponent != null)
            {
                obstacleComponent.TakeDamage(100);
            }
        }

        private void HandleMeteoriteCollision(Collider2D meteorite)
        {
            // 添加以下无敌状态检查
            if (invincibilityComponent != null && invincibilityComponent.IsInvincible())
            {
                Debug.Log("无敌状态！穿过小行星");
                return;
            }

            // 计算反弹方向：从陨石指向飞船的方向
            Vector2 collisionNormal = (transform.position - meteorite.transform.position).normalized;

            // 强制结束冲刺状态
            if (isDashing)
            {
                EndDash();
            }

            // 应用伤害并反弹
            //TakeDamage(meteoriteDamage, collisionNormal, true, meteorBounceForce);
            HandleCollisionResponse(collisionNormal, true, meteorBounceForce);
            

            Destroy(meteorite.gameObject);
        }

        private void UpdateShipColor()
        {
            if (spriteRenderer == null) return;
            
            spriteRenderer.color = normalColor;
        }
        

        public void RegisterBorderCheck(System.Func<Vector2, bool> checkFunc)
        {
            borderCheckFunc = checkFunc;
        }
    }
}
