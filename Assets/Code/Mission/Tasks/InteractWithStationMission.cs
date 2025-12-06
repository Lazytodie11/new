using UnityEngine;

namespace Code.Mission.Tasks
{
    // 与空间站交互任务
    public class InteractWithStationMission : MissionBase
    {
        private bool hasInteracted = false;
        
        public override void Initialize()
        {
            base.Initialize();
            hasInteracted = false;
        }
        
        public void StationInteracted()
        {
            if (status == MissionStatus.InProgress)
            {
                hasInteracted = true;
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
            return hasInteracted ? "Completed" : "Unfinished";
        }
    }
}