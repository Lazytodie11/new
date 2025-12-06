using System.Collections;
using System.Collections.Generic;
using Code.Mission;
using Code.Weapon;
using UnityEngine;

namespace Code.NPCShip
{
    public class NPCShip : MonoBehaviour
    {
        public int maxHealth = 100;
        private int currentHealth;
        public HealthBar.HealthBar healthBar;
        public GameObject explosionPrefab;
        
        public GameObject missilePrefab;  // NPC 导弹
        public float detectionRange; // 侦测玩家的范围
        public float attackCooldown; // 攻击间隔
        private float lastAttackTime = -1f;
        private Transform playerShip; // 玩家飞船的 Transform

        void Start()
        {
            currentHealth = maxHealth;

            if (healthBar != null)
            {
                healthBar.SetMaxHealth(maxHealth);
                healthBar.gameObject.SetActive(false);
            }

            // 使用 "userShip" 作为 Tag 查找玩家
            GameObject player = GameObject.FindGameObjectWithTag("userShip");
            if (player != null)
            {
                playerShip = player.transform;
                Debug.Log("✅ 成功找到玩家飞船: " + player.name);
            }
            else
            {
                Debug.LogError("⚠️ 未能找到玩家飞船，请确保 Tag 设为 'userShip'!");
            }
        }

        void Update()
        {
            if (playerShip != null)
            {
                float distanceToPlayer = Vector2.Distance(transform.position, playerShip.position);
                if (distanceToPlayer <= detectionRange)
                {
                    AttackPlayer();
                }
            }
        }

        void AttackPlayer()
        {
            // 攻击冷却
            if (Time.time - lastAttackTime < attackCooldown) return;
            lastAttackTime = Time.time;

            // 发射导弹
            if (missilePrefab != null && playerShip != null)
            {
                GameObject missile = Instantiate(missilePrefab, transform.position, Quaternion.identity);
                NPCMissile missileScript = missile.GetComponent<NPCMissile>();
                if (missileScript != null)
                {
                    // 只告诉导弹它要往哪儿打，其它都不管
                    missileScript.SetTargetPosition(playerShip.position);
                }
            }
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            // 添加对Bullet标签的检测
            if (other.CompareTag("Missile") || other.CompareTag("Torpedo") || other.CompareTag("Bullet"))
            {
                // 获取导弹/子弹组件以获取实际伤害值
                Missile projectile = other.GetComponent<Missile>();
                int damage = 25; // 默认伤害
        
                if (projectile != null)
                {
                    damage = projectile.damage; // 使用武器自身的伤害值
                }
        
                TakeDamage(damage);
                Destroy(other.gameObject);
            }
        }

        public void TakeDamage(int damage)
        {
            currentHealth -= damage;

            if (healthBar != null)
            {
                if (currentHealth < maxHealth && !healthBar.gameObject.activeSelf)
                {
                    healthBar.gameObject.SetActive(true);
                }
                healthBar.SetHealth(currentHealth);
            }

            if (currentHealth <= 0)
            {
                Explode();
            }
        }

        void Explode()
        {
            Debug.Log("💀 NPC Spaceship explosion ！");
            
            // 触发NPC摧毁事件
            if (GameEventManager.Instance != null)
            {
                GameEventManager.Instance.TriggerEvent(
                    new NPCDestroyedEventArgs(gameObject)
                );
            }

            if (explosionPrefab != null)
            {
                GameObject explosion = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
                ParticleSystem ps = explosion.GetComponentInChildren<ParticleSystem>();
                if (ps != null)
                {
                    ps.Play();
                }
            }

            if (healthBar != null)
            {
                Destroy(healthBar.gameObject);
            }

            Destroy(gameObject);
        }
    }
}
