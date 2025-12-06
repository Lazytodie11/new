using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Code.UserShip;

namespace Code.ShipAbilities
{
    public class ShipInvincibility : MonoBehaviour
    {
        // 无敌状态配置
        [Header("无敌能力设置")]
        public float invincibleDuration = 2f;        // 无敌持续时间
        public float invincibleCooldown = 5f;        // 无敌冷却时间
        public KeyCode invincibleKey = KeyCode.LeftShift;   // 无敌触发按键

        [Header("视觉效果")]
        public Color invincibleColor = new Color(1f, 1f, 0.5f, 0.7f);  // 无敌时的颜色 - 金色
        public ParticleSystem invincibleEffect;      // 可选的无敌粒子效果
        
        [Header("保护罩设置")]
        public Color shieldColor = new Color(0.5f, 0.8f, 1f, 0.4f);  // 保护罩颜色
        public float shieldSize = 1.5f;              // 保护罩大小（相对于飞船）
        private GameObject shieldObject;             // 保护罩游戏对象
        private SpriteRenderer shieldRenderer;       // 保护罩渲染器

        // 私有状态变量
        public float lastInvincibleTime = -5f;      // 上次无敌时间
        private bool isInvincible = false;           // 是否处于无敌状态
        private float invincibleTimer = 0f;          // 无敌计时器

        // 组件引用
        private Code.UserShip.UserShip userShip;     // 飞船控制脚本引用
        private SpriteRenderer shipRenderer;         // 飞船渲染器
        private Color originalColor;                 // 原始颜色
        private bool isInvincibleColorApplied = false; // 是否已应用无敌颜色

        void Start()
        {
            Debug.Log("ShipInvincibility Start");
            
            // 获取必要组件
            userShip = GetComponent<Code.UserShip.UserShip>();
            shipRenderer = GetComponent<SpriteRenderer>();

            if (userShip == null)
            {
                Debug.LogError("ShipInvincibility 需要附加到具有 UserShip 组件的游戏对象上");
                enabled = false;
                return;
            }

            // 初始化无敌粒子效果
            if (invincibleEffect != null)
            {
                invincibleEffect.Stop();
            }
            
            // 创建保护罩对象
            CreateShieldObject();
            
            Debug.Log("ShipInvincibility初始化完成");
        }
        
        // 创建保护罩游戏对象
        private void CreateShieldObject()
        {
            Debug.Log("开始创建保护罩");
            
            // 创建一个新的游戏对象作为保护罩
            shieldObject = new GameObject("InvincibilityShield");
            shieldObject.transform.SetParent(transform);
            shieldObject.transform.localPosition = Vector3.zero;
            
            // 添加SpriteRenderer组件
            shieldRenderer = shieldObject.AddComponent<SpriteRenderer>();
            
            // 创建一个简单的圆形纹理作为保护罩
            Texture2D texture = new Texture2D(128, 128);
            Vector2 center = new Vector2(64, 64);
            float radius = 60f;
            
            for (int y = 0; y < texture.height; y++)
            {
                for (int x = 0; x < texture.width; x++)
                {
                    float distance = Vector2.Distance(new Vector2(x, y), center);
                    if (distance <= radius)
                    {
                        // 边缘渐变效果
                        float alpha = 1.0f - (distance / radius) * 0.8f;
                        texture.SetPixel(x, y, new Color(shieldColor.r, shieldColor.g, shieldColor.b, alpha));
                    }
                    else
                    {
                        texture.SetPixel(x, y, Color.clear);
                    }
                }
            }
            
            texture.Apply();
            Sprite shieldSprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));
            
            shieldRenderer.sprite = shieldSprite;
            shieldRenderer.color = shieldColor;
            
            // 设置保护罩的大小
            shieldObject.transform.localScale = new Vector3(shieldSize, shieldSize, 1f);
            
            // 设置渲染顺序
            shieldRenderer.sortingOrder = shipRenderer != null ? shipRenderer.sortingOrder + 1 : 1;
            
            // 初始时隐藏保护罩
            shieldObject.SetActive(false);
            
            Debug.Log("保护罩创建完成");
        }

        void Update()
        {
            // 检测无敌触发
            if (Input.GetKeyDown(invincibleKey) && CanActivateInvincible())
            {
                StartInvincible();
            }

            // 更新无敌状态
            if (isInvincible)
            {
                UpdateInvincible();
            }
        }

        private bool CanActivateInvincible()
        {
            return Time.time - lastInvincibleTime >= invincibleCooldown && !isInvincible;
        }

        private void StartInvincible()
        {
            Debug.Log("激活无敌状态");
            
            lastInvincibleTime = Time.time;
            isInvincible = true;
            invincibleTimer = invincibleDuration;

            // 保存原始颜色
            if (shipRenderer != null && !isInvincibleColorApplied)
            {
                originalColor = shipRenderer.color;
                shipRenderer.color = invincibleColor;
                isInvincibleColorApplied = true;
            }

            // 显示保护罩
            if (shieldObject != null)
            {
                shieldObject.SetActive(true);
                Debug.Log("保护罩已激活");
                StartCoroutine(PulseShield());
            }
            else
            {
                Debug.LogError("保护罩对象为空，无法激活");
            }
            
            // 播放无敌粒子效果
            if (invincibleEffect != null)
            {
                invincibleEffect.Play();
            }

            Debug.Log("激活无敌模式！持续 " + invincibleDuration + " 秒");
        }
        
        // 保护罩脉冲效果
        private IEnumerator PulseShield()
        {
            if (shieldRenderer == null) 
            {
                Debug.LogError("保护罩渲染器为空");
                yield break;
            }
            
            Debug.Log("开始保护罩脉冲效果");
            
            float pulseSpeed = 3f; // 脉冲速度
            float minAlpha = 0.2f; // 最小透明度
            float maxAlpha = 0.7f; // 最大透明度
            
            while (isInvincible)
            {
                // 计算当前脉冲值（0-1之间）
                float pulse = Mathf.PingPong(Time.time * pulseSpeed, 1.0f);
                
                // 应用透明度变化
                Color currentColor = shieldRenderer.color;
                currentColor.a = Mathf.Lerp(minAlpha, maxAlpha, pulse);
                shieldRenderer.color = currentColor;
                
                // 如果无敌即将结束，增加闪烁频率
                if (invincibleTimer < invincibleDuration * 0.3f)
                {
                    currentColor.a = Mathf.PingPong(Time.time * pulseSpeed * 3, 1.0f) * maxAlpha;
                    shieldRenderer.color = currentColor;
                }
                
                yield return null;
            }
            
            Debug.Log("保护罩脉冲效果结束");
        }

        private void UpdateInvincible()
        {
            if (invincibleTimer > 0)
            {
                invincibleTimer -= Time.deltaTime;

                // 无敌效果闪烁（可选）
                if (shipRenderer != null && invincibleTimer < invincibleDuration * 0.3f)
                {
                    // 在最后30%的时间内闪烁提示即将结束
                    float blinkValue = Mathf.PingPong(Time.time * 10, 1.0f);
                    shipRenderer.color = Color.Lerp(invincibleColor, originalColor, blinkValue);
                }

                // 无敌时间结束
                if (invincibleTimer <= 0)
                {
                    EndInvincible();
                }
            }
        }

        private void EndInvincible()
        {
            Debug.Log("结束无敌状态");
            
            isInvincible = false;

            // 恢复原始颜色
            if (shipRenderer != null && isInvincibleColorApplied)
            {
                shipRenderer.color = originalColor;
                isInvincibleColorApplied = false;
            }
            
            // 隐藏保护罩
            if (shieldObject != null)
            {
                shieldObject.SetActive(false);
                Debug.Log("保护罩已隐藏");
            }

            // 停止无敌粒子效果
            if (invincibleEffect != null)
            {
                invincibleEffect.Stop();
            }

            Debug.Log("无敌模式结束");
        }

        public bool IsInvincible()
        {
            return isInvincible;
        }

        public float GetRemainingInvincibleTime()
        {
            return isInvincible ? invincibleTimer : 0f;
        }

        public float GetCooldownRemainingTime()
        {
            float remainingCooldown = invincibleCooldown - (Time.time - lastInvincibleTime);
            return Mathf.Max(0, remainingCooldown);
        }
    }
}