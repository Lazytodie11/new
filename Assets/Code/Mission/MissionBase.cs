using System;
using UnityEngine;

namespace Code.Mission
{
    // 基础任务类
    public abstract class MissionBase : MonoBehaviour, IMission
    {
        [SerializeField] protected string missionID;
        [SerializeField] protected string title;
        [SerializeField] protected string description;
        [SerializeField] protected MissionStatus status = MissionStatus.NotStarted;
        [SerializeField] protected bool isPrerequisiteForNextMission = true;
        [SerializeField] public bool autoActivateNextMission = true;
        
        public string MissionID => missionID;
        public string Title => title;
        public string Description => description;
        public MissionStatus Status => status;
        public bool IsCompleted => status == MissionStatus.Completed;
        
        public event Action<IMission> OnMissionStatusChanged;
        
        public virtual void Initialize()
        {
            status = MissionStatus.NotStarted;
        }
        
        public virtual void StartMission()
        {
            if (status == MissionStatus.NotStarted)
            {
                status = MissionStatus.InProgress;
                OnStatusChanged();
                Debug.Log($"任务开始: {title}");
            }
        }
        
        public virtual void CompleteMission()
        {
            if (status == MissionStatus.InProgress)
            {
                status = MissionStatus.Completed;
                OnStatusChanged();
                Debug.Log($"mission success: {title}");
            }
        }
        
        public virtual void FailMission()
        {
            if (status == MissionStatus.InProgress)
            {
                status = MissionStatus.Failed;
                OnStatusChanged();
                Debug.Log($"mission failed: {title}");
            }
        }
        
        protected virtual void OnStatusChanged()
        {
            OnMissionStatusChanged?.Invoke(this);
        }
        
        public abstract void UpdateProgress();
        public abstract string GetProgressText();
    }
}