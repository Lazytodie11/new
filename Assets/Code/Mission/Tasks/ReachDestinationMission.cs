using UnityEngine;

namespace Code.Mission.Tasks
{
    // 到达目的地任务
    public class ReachDestinationMission : MissionBase
    {
        private bool hasReached = false;
        
        public override void Initialize()
        {
            base.Initialize();
            hasReached = false;
        }
        
        public void DestinationReached()
        {
            if (status == MissionStatus.InProgress)
            {
                hasReached = true;
                UpdateProgress();
                CompleteMission();
            }
        }
        
        public override void UpdateProgress()
        {
            OnStatusChanged();
        }
        
        public override string GetProgressText()
        {
            return hasReached ? "Completed" : "Go to the checkpoint";
        }
    }
}