using UnityEngine;

namespace Code.Mission.Tasks
{
    // 摧毁NPC任务
    public class DestroyNPCMission : MissionBase
    {
        public int totalNPCsToDestroy = 4;
        private int destroyedNPCs = 0;
        
        public override void Initialize()
        {
            base.Initialize();
            destroyedNPCs = 0;
        }
        
        public void NPCDestroyed()
        {
            if (status == MissionStatus.InProgress)
            {
                destroyedNPCs++;
                UpdateProgress();
                
                if (destroyedNPCs >= totalNPCsToDestroy)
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
            return $"Progress: {destroyedNPCs}/{totalNPCsToDestroy}";
        }
    }
}