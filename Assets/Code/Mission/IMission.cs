using System;

namespace Code.Mission
{
    // 任务状态枚举
    public enum MissionStatus
    {
        NotStarted,
        InProgress,
        Completed,
        Failed
    }
    
    // 任务接口
    public interface IMission
    {
        string MissionID { get; }
        string Title { get; }
        string Description { get; }
        MissionStatus Status { get; }
        bool IsCompleted { get; }
        
        void Initialize();
        void UpdateProgress();
        string GetProgressText();
        
        event Action<IMission> OnMissionStatusChanged;
    }
}