using UnityEngine;

namespace Code.Mission
{
    // NPC摧毁事件参数
    public class NPCDestroyedEventArgs : GameEventArgs
    {
        public GameObject DestroyedNPC { get; private set; }
        
        public NPCDestroyedEventArgs(GameObject npc)
        {
            EventType = GameEventType.NPCDestroyed;
            DestroyedNPC = npc;
        }
    }
    
    // 资源收集事件参数
    public class ResourceCollectedEventArgs : GameEventArgs
    {
        public int Amount { get; private set; }
        
        public ResourceCollectedEventArgs(int amount)
        {
            EventType = GameEventType.ResourceCollected;
            Amount = amount;
        }
    }
    
    // 空间站互动事件参数
    public class StationInteractedEventArgs : GameEventArgs
    {
        public GameObject Station { get; private set; }
        
        public StationInteractedEventArgs(GameObject station)
        {
            EventType = GameEventType.StationInteracted;
            Station = station;
        }
    }
    
    // 到达目的地事件参数
    public class DestinationReachedEventArgs : GameEventArgs
    {
        public GameObject Destination { get; private set; }
        
        public DestinationReachedEventArgs(GameObject destination)
        {
            EventType = GameEventType.DestinationReached;
            Destination = destination;
        }
    }
}