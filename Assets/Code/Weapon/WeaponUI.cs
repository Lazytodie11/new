using UnityEngine;
using UnityEngine.UI;
using Code.UserShip;
using Code.ShipAbilities;

namespace Code.Weapon
{
    public class WeaponUI : MonoBehaviour
    {
        // 导弹UI元素
        public Image missileIcon;             // 导弹图标
        public Image missileCooldownFill;     // 导弹冷却时间填充图像
        
        
        // 鱼雷UI元素
        public Image torpedoIcon;             // 鱼雷图标
        public Image torpedoCooldownFill;     // 鱼雷冷却时间填充图像
        
        // EM Railgun UI元素
        public Image emRailgunIcon;           // EM Railgun图标
        public Image emRailgunCooldownFill;   // EM Railgun冷却时间填充图像
        
        // Shield UI元素
        public Image shieldIcon;              // 保护罩图标
        public Image shieldCooldownFill;      // 保护罩冷却时间填充图像
        
        
        // 引用玩家飞船脚本以获取冷却时间
        private UserShip.UserShip userShip;
        private ShipInvincibility shipInvincibility; // 引用无敌能力脚本
        
        void Start()
        {
            // 找到场景中的玩家飞船
            userShip = FindObjectOfType<UserShip.UserShip>();
            if (userShip == null)
            {
                Debug.LogError("未找到UserShip组件，武器UI无法正常工作！");
                return;
            }
            
            shipInvincibility = userShip.GetComponent<ShipInvincibility>();
            if (shipInvincibility == null)
            {
                Debug.LogError("未找到ShipInvincibility组件，盾牌UI无法正常工作！");
            }
        }
        
        void Update()
        {
            if (userShip == null) return;
            
            // 更新导弹冷却显示
            float missileReadyPercentage = Mathf.Min(1.0f, (Time.time - userShip.lastMissileTime) / userShip.missileCooldown);
            if (missileCooldownFill != null)
            {
                missileCooldownFill.fillAmount = missileReadyPercentage;
            }
            
            // 更新鱼雷冷却显示
            float torpedoReadyPercentage = Mathf.Min(1.0f, (Time.time - userShip.lastTorpedoTime) / userShip.torpedoCooldown);
            if (torpedoCooldownFill != null)
            {
                torpedoCooldownFill.fillAmount = torpedoReadyPercentage;
            }
            
            // 更新EM Railgun冷却显示
            float emRailgunReadyPercentage = Mathf.Min(1.0f, (Time.time - userShip.lastBulletTime) / userShip.bulletCooldown);
            if (emRailgunCooldownFill != null)
            {
                emRailgunCooldownFill.fillAmount = emRailgunReadyPercentage;
            }
            
            // 更新 shield 冷却显示
            float shieldReadyPercentage = Mathf.Min(1.0f, (Time.time - shipInvincibility.lastInvincibleTime) / shipInvincibility.invincibleCooldown);
            if (shieldCooldownFill != null)
            {
                shieldCooldownFill.fillAmount = shieldReadyPercentage;
            }
            
            
            // 更新武器图标的颜色，冷却完成时高亮显示
            if (missileIcon != null)
            {
                missileIcon.color = missileReadyPercentage >= 1.0f ? Color.white : new Color(0.3f, 0.3f, 0.3f, 0.9f);
            }
            
            if (torpedoIcon != null)
            {
                torpedoIcon.color = torpedoReadyPercentage >= 1.0f ? Color.white : new Color(0.3f, 0.3f, 0.3f, 0.9f);
            }
            
            if (emRailgunIcon != null)
            {
                emRailgunIcon.color = emRailgunReadyPercentage >= 1.0f ? Color.white : new Color(0.3f, 0.3f, 0.3f, 0.9f);
            }
            
            if (shieldIcon != null)
            {
                shieldIcon.color = shieldReadyPercentage >= 1.0f ? Color.white : new Color(0.3f, 0.3f, 0.3f, 0.9f);
            }
        }
        
    }
}