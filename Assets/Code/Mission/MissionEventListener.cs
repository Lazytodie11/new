using Code.Mission.Tasks;
using UnityEngine;

namespace Code.Mission
{
    public class MissionEventListener : MonoBehaviour
    {
        private DestroyNPCMission destroyNPCMission;
        private CollectResourcesMission collectResourcesMission;
        private InteractWithStationMission interactWithStationMission;
        private ReachDestinationMission reachDestinationMission;
        
        private void Start()
        {
            // 查找任务管理器中的任务
            MissionManager manager = MissionManager.Instance;
            if (manager != null)
            {
                foreach (var mission in manager.missionSequence)
                {
                    if (mission is DestroyNPCMission npcMission)
                    {
                        destroyNPCMission = npcMission;
                    }
                    else if (mission is CollectResourcesMission resourcesMission)
                    {
                        collectResourcesMission = resourcesMission;
                    }
                    else if (mission is InteractWithStationMission stationMission)
                    {
                        interactWithStationMission = stationMission;
                    }
                    else if (mission is ReachDestinationMission destinationMission)
                    {
                        reachDestinationMission = destinationMission;
                    }
                }
            }
            
            // 注册事件监听
            if (GameEventManager.Instance != null)
            {
                GameEventManager.Instance.OnGameEvent += HandleGameEvent;
            }
        }
        
        private void OnDestroy()
        {
            // 取消事件监听
            if (GameEventManager.Instance != null)
            {
                GameEventManager.Instance.OnGameEvent -= HandleGameEvent;
            }
        }
        
        private void HandleGameEvent(GameEventArgs eventArgs)
        {
            switch (eventArgs.EventType)
            {
                case GameEventType.NPCDestroyed:
                    if (destroyNPCMission != null && 
                        MissionManager.Instance.IsCurrentMission(destroyNPCMission.MissionID))
                    {
                        destroyNPCMission.NPCDestroyed();
                    }
                    break;
                
                case GameEventType.ResourceCollected:
                    if (collectResourcesMission != null && 
                        MissionManager.Instance.IsCurrentMission(collectResourcesMission.MissionID))
                    {
                        var args = eventArgs as ResourceCollectedEventArgs;
                        if (args != null)
                        {
                            collectResourcesMission.ResourceCollected(args.Amount);
                        }
                    }
                    break;
                
                case GameEventType.StationInteracted:
                    if (interactWithStationMission != null && 
                        MissionManager.Instance.IsCurrentMission(interactWithStationMission.MissionID))
                    {
                        interactWithStationMission.StationInteracted();
                    }
                    break;
                
                case GameEventType.DestinationReached:
                    if (reachDestinationMission != null && 
                        MissionManager.Instance.IsCurrentMission(reachDestinationMission.MissionID))
                    {
                        reachDestinationMission.DestinationReached();
                    }
                    break;
            }
        }
    }
}