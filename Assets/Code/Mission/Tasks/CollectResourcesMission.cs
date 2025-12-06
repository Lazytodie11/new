using UnityEngine;

namespace Code.Mission.Tasks
{
    // 收集资源任务
    public class CollectResourcesMission : MissionBase
    {
        // 资源收集任务配置 
        public int totalResourcesToCollect = 10;
        private int collectedResources = 0;
        
        public override void Initialize()
        {
            base.Initialize();
            collectedResources = 0;
        }
        
        public void ResourceCollected(int amount)
        {
            if (status == MissionStatus.InProgress)
            {
                collectedResources += amount;
                UpdateProgress();
                
                if (collectedResources >= totalResourcesToCollect)
                {
                    CompleteMission();
                }
            }
        }
        
        public override void UpdateProgress()
        {
            OnStatusChanged();
        }
        
        public override string GetProgressText()
        {
            return $"Progress: {collectedResources}/{totalResourcesToCollect}";
        }
    }
}