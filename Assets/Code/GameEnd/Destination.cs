using UnityEngine;
using Code.Mission;
using Code.Mission.Tasks; // 添加这一行，明确引用Tasks命名空间

namespace Code.GameEnd
{
    public class Destination : MonoBehaviour
    {
        public GameObject gameOverImage;
        public GameObject missionCompleteImage; // 新增任务完成UI

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("userShip"))
            {
                // 触发到达目的地事件
                if (GameEventManager.Instance != null)
                {
                    GameEventManager.Instance.TriggerEvent(
                        new DestinationReachedEventArgs(gameObject)
                    );
                }
                
                // 检查是否为当前任务
                bool isReachDestinationMission = false;
                
                if (MissionManager.Instance != null)
                {
                    var currentMission = MissionManager.Instance.GetCurrentMission();
                    isReachDestinationMission = (currentMission is ReachDestinationMission);
                }
                
                if (isReachDestinationMission)
                {
                    // 显示完成UI
                    if (missionCompleteImage != null)
                    {
                        missionCompleteImage.SetActive(true);
                    }
                    else if (gameOverImage != null)
                    {
                        gameOverImage.SetActive(true);
                    }
                }
                else
                {
                    Debug.Log("需要先完成所有任务才能抵达终点！");
                }
            }
        }
    }
}