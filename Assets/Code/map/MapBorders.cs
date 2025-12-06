using System.Collections;
using UnityEngine;
using Code.UserShip;

namespace Code.Map {
    public class MapBorders : MonoBehaviour
    {
        public int damageAmount = 5; // 每次撞墙损失的耐久度
        public float bounceMultiplier = 1.5f; // 边界反弹力度倍增器
        public float safetyOffset = 1.0f; // 安全偏移量，确保飞船不会卡在边界

        private Collider2D borderCollider;
        private float lastCollisionTime = -1f;
        private const float COLLISION_COOLDOWN = 0.1f; // 碰撞冷却时间
        
        private void Awake()
        {
            borderCollider = GetComponent<Collider2D>();
            
            if (borderCollider != null && !borderCollider.isTrigger)
            {
                borderCollider.isTrigger = true;
            }
        }
        
        // 检查点是否在边界内部
        public bool IsPointInBorder(Vector2 point)
        {
            if (borderCollider == null) return false;
            return borderCollider.OverlapPoint(point);
        }
        
        void OnTriggerEnter2D(Collider2D other)
        {
            // 只处理玩家飞船
            if (!other.CompareTag("userShip")) return;
            
            // 检查冷却时间，防止短时间内多次触发
            if (Time.time - lastCollisionTime < COLLISION_COOLDOWN) return;
            lastCollisionTime = Time.time;
            
            // 获取飞船和刚体组件
            UserShip.UserShip ship = other.GetComponent<UserShip.UserShip>();
            Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
            
            if (ship == null || rb == null) return;
            
            Vector2 shipPosition = rb.position;
            Vector2 bounceDirection = CalculateBounceDirection(shipPosition);
            ship.StopMovementAndDash();
            float borderBounceForce = ship.borderBounceForce;
            rb.velocity = Vector2.zero;
            Vector2 safePosition = shipPosition + bounceDirection * safetyOffset;
            rb.position = safePosition;
            
            rb.AddForce(bounceDirection * borderBounceForce * bounceMultiplier, ForceMode2D.Impulse);
            
            ship.TakeDamage(damageAmount, bounceDirection, true, borderBounceForce * bounceMultiplier);
            
        }
        
        // 计算反弹方向
        private Vector2 CalculateBounceDirection(Vector2 shipPosition)
        {
            if (borderCollider == null) return Vector2.up;
            
            // 获取边界碰撞体的边界信息
            Bounds bounds = borderCollider.bounds;
            Vector2 boundsCenter = bounds.center;
            Vector2 boundsMin = bounds.min;
            Vector2 boundsMax = bounds.max;
            
            // 获取最接近飞船的点（这个点肯定在边界上）
            Vector2 closestPoint = borderCollider.ClosestPoint(shipPosition);
            
            // 计算碰撞点和飞船之间的方向
            Vector2 collisionNormal = (shipPosition - closestPoint).normalized;
            
            // 如果碰撞法线太小或为零向量，则基于位置判断
            if (collisionNormal.magnitude < 0.1f)
            {
                // 判断飞船在哪个边界附近
                float leftDist = Mathf.Abs(shipPosition.x - boundsMin.x);
                float rightDist = Mathf.Abs(shipPosition.x - boundsMax.x);
                float topDist = Mathf.Abs(shipPosition.y - boundsMax.y);
                float bottomDist = Mathf.Abs(shipPosition.y - boundsMin.y);
                
                // 找出最小的距离，确定碰撞的是哪个边界
                float minDist = Mathf.Min(leftDist, rightDist, topDist, bottomDist);
                
                if (minDist == leftDist)
                {
                    // 左边界碰撞，向右反弹
                    collisionNormal = Vector2.right;
                }
                else if (minDist == rightDist)
                {
                    // 右边界碰撞，向左反弹
                    collisionNormal = Vector2.left;
                }
                else if (minDist == topDist)
                {
                    // 上边界碰撞，向下反弹
                    collisionNormal = Vector2.down;
                }
                else // bottomDist
                {
                    // 下边界碰撞，向上反弹
                    collisionNormal = Vector2.up;
                }
            }
            else
            {
                // 使用世界边界作为参考点，确定正确的反弹方向
                bool nearLeft = Mathf.Approximately(closestPoint.x, boundsMin.x);
                bool nearRight = Mathf.Approximately(closestPoint.x, boundsMax.x);
                bool nearTop = Mathf.Approximately(closestPoint.y, boundsMax.y);
                bool nearBottom = Mathf.Approximately(closestPoint.y, boundsMin.y);
                
                // 更精确地判断碰撞边界，优先考虑更接近的边界
                if (nearLeft && !nearTop && !nearBottom)
                {
                    collisionNormal = Vector2.right;
                }
                else if (nearRight && !nearTop && !nearBottom)
                {
                    collisionNormal = Vector2.left;
                }
                else if (nearTop && !nearLeft && !nearRight)
                {
                    collisionNormal = Vector2.down;
                }
                else if (nearBottom && !nearLeft && !nearRight)
                {
                    collisionNormal = Vector2.up;
                }
            }
            
            return collisionNormal;
        }
        
        void Start()
        {
            // 注册所有的飞船进行边界检测
            UserShip.UserShip[] ships = FindObjectsOfType<UserShip.UserShip>();
            foreach (var ship in ships)
            {
                ship.RegisterBorderCheck(IsPointInBorder);
            }
        }

    }
}