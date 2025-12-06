using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Code.Mission
{
    public class MissionManager : MonoBehaviour
    {
        [Header("UI 引用")]
        public GameObject missionPanel;
        public TextMeshProUGUI missionDescriptionText;
        public TextMeshProUGUI missionProgressText;
        
        [Header("任务配置")]
        public List<MissionBase> missionSequence = new List<MissionBase>();
        public bool autoStartFirstMission = true;
        
        private MissionBase currentMission;
        private int currentMissionIndex = -1;
        
        private static MissionManager _instance;
        public static MissionManager Instance { get { return _instance; } }
        
        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            
            _instance = this;
            // DontDestroyOnLoad(gameObject);
        }
        
        private void Start()
        {
            Debug.Log("MissionManager Start()");
            
            // 初始化所有任务
            foreach (var mission in missionSequence)
            {
                if (mission != null)
                {
                    mission.Initialize();
                    mission.OnMissionStatusChanged += OnMissionStatusChanged;
                    Debug.Log($"初始化任务: {mission.MissionID}");
                }
            }
            
            Debug.Log($"任务序列数量: {missionSequence.Count}");
            
            // 如果配置了自动开始，则启动第一个任务
            if (autoStartFirstMission && missionSequence.Count > 0)
            {
                Debug.Log($"自动启动第一个任务: {missionSequence[0].MissionID}");
                StartMission(0);
            }
            else
            {
                Debug.Log("未启动任何任务");
            }
        }
        
        // 开始指定索引的任务
        public void StartMission(int index)
        {
            if (index >= 0 && index < missionSequence.Count)
            {
                currentMission = missionSequence[index];
                currentMissionIndex = index;
                currentMission.StartMission();
                UpdateMissionUI();
            }
        }
        
        // 开始指定ID的任务
        public void StartMission(string missionID)
        {
            MissionBase mission = missionSequence.FirstOrDefault(m => m.MissionID == missionID);
            if (mission != null)
            {
                int index = missionSequence.IndexOf(mission);
                StartMission(index);
            }
        }
        
        // 开始下一个任务
        public void StartNextMission()
        {
            if (currentMissionIndex >= 0 && currentMissionIndex < missionSequence.Count - 1)
            {
                StartMission(currentMissionIndex + 1);
            }
            else
            {
                Debug.Log("所有任务都已完成！");
            }
        }
        
        // 获取当前任务
        public MissionBase GetCurrentMission()
        {
            return currentMission;
        }
        
        // 任务状态变更回调
        private void OnMissionStatusChanged(IMission mission)
        {
            if (ReferenceEquals(mission, currentMission))
            {
                UpdateMissionUI();
                
                // 如果当前任务完成，自动开始下一个任务
                if (mission.IsCompleted && mission is MissionBase missionBase && 
                    missionBase.autoActivateNextMission)
                {
                    StartNextMission();
                }
            }
        }
        
        // 更新任务UI显示
        private void UpdateMissionUI()
        {
            if (currentMission == null)
            {
                Debug.Log("UpdateMissionUI: 当前没有活动任务");
                if (missionPanel != null)
                {
                    missionPanel.SetActive(false);
                }
                return;
            }
            
            Debug.Log($"UpdateMissionUI: 更新任务 {currentMission.MissionID}");
            
            if (missionPanel != null)
            {
                missionPanel.SetActive(true);
            }
            
            if (missionDescriptionText != null)
            {
                missionDescriptionText.text = currentMission.Description;
            }
            
            if (missionProgressText != null)
            {
                missionProgressText.text = currentMission.GetProgressText();
            }
        }
        
        // 检查任务进度
        // public bool IsMissionCompleted(string missionID)
        // {
        //     MissionBase mission = missionSequence.FirstOrDefault(m => m.MissionID == missionID);
        //     return mission != null && mission.IsCompleted;
        // }
        
        // 检查任务是否为当前任务
        public bool IsCurrentMission(string missionID)
        {
            return currentMission != null && currentMission.MissionID == missionID;
        }
        
        
    }
}