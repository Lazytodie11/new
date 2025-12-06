using UnityEngine;
using Code.Mission;
using Code.UserShip;

namespace Code.SpaceStation
{
    public class SpaceStation : MonoBehaviour
    {
        // 空间站设置
        public float interactionRadius = 8f; // 互动半径
        public GameObject interactionPrompt; // UI提示玩家可以互动
        public KeyCode interactKey = KeyCode.F; // 互动按键
        
        // 范围视觉效果
        public GameObject rangeVisualObject; // 在Unity中创建的范围视觉效果对象
        public bool showRangeVisual = true; // 是否显示范围视觉效果
        
        // 血量恢复功能
        public bool enableHealing = true; // 是否启用血量恢复功能
        public KeyCode healingKey = KeyCode.H; // 治疗触发按键
        public float healingRate; // 每秒恢复血量
        public float healingInterval = 1f; // 治疗间隔时间（秒）
        public int maxHealingHealth = 100; // 最大恢复血量
        
        private Transform playerShip; // 玩家飞船
        private UserShip.UserShip playerShipScript; // 玩家飞船脚本
        private bool canInteract = false; // 是否可以互动
        private bool isHealing = false; // 是否正在治疗
        
        private float healAccumulator = 0f; // 治疗累积器
        private float lastHealTime = 0f; // 上次治疗时间
        
        private void Start()
        {   
            // 隐藏互动提示
            if (interactionPrompt != null)
            {
                interactionPrompt.SetActive(false);
            }
            
            // 查找玩家飞船
            GameObject player = GameObject.FindGameObjectWithTag("userShip");
            if (player != null)
            {
                playerShip = player.transform;
                playerShipScript = player.GetComponent<UserShip.UserShip>();
                
                if (playerShipScript == null)
                {
                    Debug.LogError("无法获取玩家飞船的UserShip组件，治疗功能将无法工作！");
                }
            }
            
            // 初始化范围视觉效果
            if (rangeVisualObject != null)
            {
                // 确保SpriteRenderer可见度设置正确
                SpriteRenderer renderer = rangeVisualObject.GetComponent<SpriteRenderer>();
                if (renderer != null)
                {
                    // 设置更高的渲染顺序
                    renderer.sortingOrder = 99;
                }
                
                // 初始时隐藏范围视觉效果
                rangeVisualObject.SetActive(false);
            }
        }
        
        private void Update()
        {
            if (playerShip == null) return;
            
            // 检查玩家是否在互动范围内
            float distanceToPlayer = Vector2.Distance(transform.position, playerShip.position);
            bool isPlayerInRange = distanceToPlayer <= interactionRadius;
            
            // 更新互动状态和提示
            canInteract = isPlayerInRange;
            
            // 更新UI提示
            if (interactionPrompt != null)
            {
                interactionPrompt.SetActive(canInteract);
            }
            
            // 更新范围视觉效果
            if (rangeVisualObject != null && showRangeVisual)
            {
                rangeVisualObject.SetActive(isPlayerInRange);
            }
            
            // 检测互动按键
            if (canInteract && Input.GetKeyDown(interactKey))
            {
                Interact();
            }
            
            // 治疗功能 - 修改为按下H键时才治疗
            if (enableHealing && isPlayerInRange && playerShipScript != null)
            {
                // 检测是否按下治疗键
                if (Input.GetKey(healingKey))
                {
                    TryHealPlayer();
                }
                else if (isHealing)
                {
                    isHealing = false;
                    healAccumulator = 0f;
                    Debug.Log("停止恢复飞船耐久度");
                }
            }
            else if (isHealing)
            {
                isHealing = false;
                healAccumulator = 0f;
                Debug.Log("停止恢复飞船耐久度");
            }
        }
        
        private void TryHealPlayer()
        {
            // 获取玩家当前耐久度
            int currentDurability = GetPlayerCurrentDurability();
            
            // 如果血量低于最大恢复值，开始治疗
            if (currentDurability < maxHealingHealth)
            {
                if (!isHealing)
                {
                    isHealing = true;
                    healAccumulator = 0f;
                    lastHealTime = Time.time;
                    Debug.Log("开始恢复飞船耐久度");
                }
                
                // 检查是否达到治疗间隔
                if (Time.time - lastHealTime >= healingInterval)
                {
                    // 计算本次增加的血量（每次治疗间隔增加healingRate点）
                    int healAmount = Mathf.FloorToInt(healingRate);
                    
                    // 处理小数部分
                    healAccumulator += (healingRate - healAmount);
                    if (healAccumulator >= 1f)
                    {
                        healAmount += 1;
                        healAccumulator -= 1f;
                    }
                    
                    // 确保至少恢复1点
                    healAmount = Mathf.Max(1, healAmount);
                    
                    // 应用治疗
                    if (healAmount > 0)
                    {
                        HealPlayer(healAmount);
                    }
                    
                    // 更新下次治疗时间
                    lastHealTime = Time.time;
                }
            }
            else if (isHealing)
            {
                // 已达到最大血量，停止治疗
                isHealing = false;
                healAccumulator = 0f;
                Debug.Log("达到最大血量，停止恢复");
            }
        }
        
        private int GetPlayerCurrentDurability()
        {
            // 使用反射获取玩家飞船当前耐久度
            System.Reflection.FieldInfo field = typeof(UserShip.UserShip).GetField("currentDurability", 
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                
            if (field != null)
            {
                return (int)field.GetValue(playerShipScript);
            }
            
            return 0; // 如果无法获取，返回0
        }
        
        private int GetPlayerMaxDurability()
        {
            // 获取玩家飞船最大耐久度
            System.Reflection.FieldInfo field = typeof(UserShip.UserShip).GetField("maxDurability", 
                System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
                
            if (field != null)
            {
                return (int)field.GetValue(playerShipScript);
            }
            
            return 100; // 默认值
        }
        
        private void HealPlayer(int amount)
        {
            // 使用反射获取和设置私有字段
            System.Reflection.FieldInfo durabilityField = typeof(UserShip.UserShip).GetField("currentDurability", 
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                
            if (durabilityField != null)
            {
                // 获取当前耐久度
                int currentDurability = (int)durabilityField.GetValue(playerShipScript);
                
                // 计算新的耐久度，不超过最大恢复值
                int newDurability = Mathf.Min(
                    maxHealingHealth, 
                    currentDurability + amount
                );
                
                // 设置新的耐久度
                durabilityField.SetValue(playerShipScript, newDurability);
                
                // 更新UI
                UpdateHealthUI(newDurability);
                
                Debug.Log($"恢复了 {amount} 点耐久度，当前耐久度: {newDurability}");
            }
        }
        
        private void UpdateHealthUI(int newHealth)
        {
            // 获取healthBar引用
            System.Reflection.FieldInfo healthBarField = typeof(UserShip.UserShip).GetField("healthBar", 
                System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
                
            if (healthBarField != null)
            {
                var healthBar = healthBarField.GetValue(playerShipScript) as Code.HealthBar.HealthBar;
                
                if (healthBar != null)
                {
                    // 更新血量显示
                    healthBar.SetHealth(newHealth);
                }
            }
            
            // 调用UpdateShipColor方法来更新飞船颜色
            System.Reflection.MethodInfo updateColorMethod = typeof(UserShip.UserShip).GetMethod("UpdateShipColor", 
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                
            if (updateColorMethod != null)
            {
                updateColorMethod.Invoke(playerShipScript, null);
            }
        }
        
        private void Interact()
        {
            // 触发空间站交互事件
            if (GameEventManager.Instance != null)
            {
                GameEventManager.Instance.TriggerEvent(
                    new StationInteractedEventArgs(gameObject)
                );
                Debug.Log("已触发空间站交互事件");
            }
            else
            {
                Debug.LogError("GameEventManager实例为空，无法触发事件！");
            }
            
            Debug.Log("与空间站互动完成，资源已交付！");
        }
        
        // 可视化互动范围（仅在编辑器中）
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, interactionRadius);
            
            // 如果启用治疗，显示治疗范围（使用相同的半径但不同颜色）
            if (enableHealing)
            {
                Gizmos.color = new Color(0, 1, 0, 0.3f); // 绿色
                Gizmos.DrawWireSphere(transform.position, interactionRadius);
            }
        }
    }
}