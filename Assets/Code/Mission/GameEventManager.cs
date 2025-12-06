using System;
using UnityEngine;

namespace Code.Mission
{
    // 事件类型枚举
    public enum GameEventType
    {
        NPCDestroyed,
        ResourceCollected,
        StationInteracted,
        DestinationReached
    }
    
    // 事件参数基类
    public class GameEventArgs
    {
        public GameEventType EventType { get; protected set; }
    }
    
    // 事件管理器
    public class GameEventManager : MonoBehaviour
    {
        // 单例模式
        private static GameEventManager _instance;
        public static GameEventManager Instance => _instance;
        
        // 事件委托
        public event Action<GameEventArgs> OnGameEvent;
        
        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }
        
        // 触发事件
        public void TriggerEvent(GameEventArgs eventArgs)
        {
            OnGameEvent?.Invoke(eventArgs);
        }
    }
}