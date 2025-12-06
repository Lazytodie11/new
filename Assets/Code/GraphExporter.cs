using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Code.RouteOptimization
{
    /// <summary>
    /// 将Unity场景数据导出为graph.json供Python优化器使用
    /// </summary>
    public class GraphExporter : MonoBehaviour
    {
        [Header("节点引用")]
        [Tooltip("玩家飞船（起点）")]
        public Transform playerShip;
        
        [Tooltip("目的地（终点）")]
        public Transform destination;
        
        [Tooltip("空间站列表")]
        public List<Transform> stations = new List<Transform>();
        
        [Tooltip("行星列表（可作为路径点）")]
        public List<Transform> planets = new List<Transform>();
        
        [Header("危险源引用")]
        [Tooltip("NPC敌舰列表")]
        public List<Transform> npcShips = new List<Transform>();
        
        [Tooltip("陨石/障碍物列表")]
        public List<Transform> obstacles = new List<Transform>();
        
        [Header("危险计算参数")]
        [Tooltip("NPC威胁半径")]
        public float npcThreatRadius = 50f;
        
        [Tooltip("NPC威胁权重")]
        public float npcThreatWeight = 0.6f;
        
        [Tooltip("陨石威胁半径")]
        public float obstacleThreatRadius = 30f;
        
        [Tooltip("陨石威胁权重")]
        public float obstacleThreatWeight = 0.4f;
        
        [Header("优化参数")]
        [Tooltip("时间vs风险权衡 (0=纯风险, 1=纯时间)")]
        [Range(0f, 1f)]
        public float alpha = 0.5f;
        
        [Tooltip("风险敏感度")]
        public float beta = 2.0f;
        
        [Tooltip("燃料预算")]
        public float fuelMax = 200f;
        
        [Tooltip("飞船速度（用于计算时间）")]
        public float shipSpeed = 5f;
        
        [Tooltip("燃料消耗率（每单位距离）")]
        public float fuelPerDistance = 0.5f;
        
        [Header("导出设置")]
        [Tooltip("导出文件路径")]
        public string exportPath = "Assets/StreamingAssets/graph.json";
        
        [Tooltip("边采样点数量（用于hazard计算）")]
        public int edgeSampleCount = 10;
        
        // 内部数据结构
        [Serializable]
        private class NodeData
        {
            public string id;
            public float x;
            public float y;
            public string type;
        }
        
        [Serializable]
        private class EdgeData
        {
            public string u;
            public string v;
            public float time;
            public float hazard;
            public float fuel;
        }
        
        [Serializable]
        private class GraphData
        {
            public float alpha;
            public float beta;
            public float fuel_max;
            public string start;
            public string goal;
            public List<NodeData> nodes;
            public List<EdgeData> edges;
        }
        
        /// <summary>
        /// 自动收集场景中所有障碍物
        /// </summary>
        [ContextMenu("Auto Collect All Obstacles")]
        public void AutoCollectObstacles()
        {
            obstacles.Clear();
            
            // 查找场景中所有带 Obstacle 组件的物体
            var allObstacles = FindObjectsOfType<Code.Obstacle.Obstacle>();
            
            foreach (var obs in allObstacles)
            {
                obstacles.Add(obs.transform);
            }
            
            Debug.Log($"已自动收集 {obstacles.Count} 个障碍物");
        }
        
        /// <summary>
        /// 自动收集场景中所有NPC飞船
        /// </summary>
        [ContextMenu("Auto Collect All NPCs")]
        public void AutoCollectNPCs()
        {
            npcShips.Clear();
            
            // 查找场景中所有带 NPCShip 组件的物体
            var allNPCs = FindObjectsOfType<Code.NPCShip.NPCShip>();
            
            foreach (var npc in allNPCs)
            {
                npcShips.Add(npc.transform);
            }
            
            Debug.Log($"已自动收集 {npcShips.Count} 个NPC飞船");
        }
        
        /// <summary>
        /// 自动收集所有危险源（障碍物+NPC）
        /// </summary>
        [ContextMenu("Auto Collect All Hazards")]
        public void AutoCollectAllHazards()
        {
            AutoCollectObstacles();
            AutoCollectNPCs();
            Debug.Log($"总计: {obstacles.Count} 个障碍物, {npcShips.Count} 个NPC");
        }
        
        /// <summary>
        /// 在编辑器中点击按钮导出
        /// </summary>
        [ContextMenu("Export Graph JSON")]
        public void ExportGraph()
        {
            Debug.Log("开始导出场景图数据...");
            
            // 构建节点列表
            List<NodeData> nodes = BuildNodes();
            
            // 构建边列表（全连接图）
            List<EdgeData> edges = BuildEdges(nodes);
            
            // 构建完整数据
            GraphData graphData = new GraphData
            {
                alpha = this.alpha,
                beta = this.beta,
                fuel_max = this.fuelMax,
                start = "player",
                goal = "destination",
                nodes = nodes,
                edges = edges
            };
            
            // 序列化为JSON
            string json = JsonUtility.ToJson(graphData, true);
            
            // 确保目录存在
            string directory = Path.GetDirectoryName(exportPath);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
            
            // 写入文件
            File.WriteAllText(exportPath, json);
            
            Debug.Log($"图数据已导出到: {exportPath}");
            Debug.Log($"节点数: {nodes.Count}, 边数: {edges.Count}");
            
            #if UNITY_EDITOR
            UnityEditor.AssetDatabase.Refresh();
            #endif
        }
        
        private List<NodeData> BuildNodes()
        {
            List<NodeData> nodes = new List<NodeData>();
            
            // 添加玩家位置（起点）
            if (playerShip != null)
            {
                nodes.Add(new NodeData
                {
                    id = "player",
                    x = playerShip.position.x,
                    y = playerShip.position.y,
                    type = "start"
                });
            }
            
            // 添加目的地（终点）
            if (destination != null)
            {
                nodes.Add(new NodeData
                {
                    id = "destination",
                    x = destination.position.x,
                    y = destination.position.y,
                    type = "goal"
                });
            }
            
            // 添加空间站
            for (int i = 0; i < stations.Count; i++)
            {
                if (stations[i] != null)
                {
                    nodes.Add(new NodeData
                    {
                        id = $"station_{i}",
                        x = stations[i].position.x,
                        y = stations[i].position.y,
                        type = "station"
                    });
                }
            }
            
            // 添加行星
            for (int i = 0; i < planets.Count; i++)
            {
                if (planets[i] != null)
                {
                    nodes.Add(new NodeData
                    {
                        id = $"planet_{i}",
                        x = planets[i].position.x,
                        y = planets[i].position.y,
                        type = "planet"
                    });
                }
            }
            
            return nodes;
        }
        
        private List<EdgeData> BuildEdges(List<NodeData> nodes)
        {
            List<EdgeData> edges = new List<EdgeData>();
            
            // 全连接：每对节点之间创建一条边
            for (int i = 0; i < nodes.Count; i++)
            {
                for (int j = i + 1; j < nodes.Count; j++)
                {
                    NodeData nodeA = nodes[i];
                    NodeData nodeB = nodes[j];
                    
                    Vector2 posA = new Vector2(nodeA.x, nodeA.y);
                    Vector2 posB = new Vector2(nodeB.x, nodeB.y);
                    
                    float distance = Vector2.Distance(posA, posB);
                    float time = distance / shipSpeed;
                    float hazard = CalculateEdgeHazard(posA, posB);
                    float fuel = distance * fuelPerDistance;
                    
                    // 添加双向边
                    edges.Add(new EdgeData
                    {
                        u = nodeA.id,
                        v = nodeB.id,
                        time = time,
                        hazard = hazard,
                        fuel = fuel
                    });
                    
                    edges.Add(new EdgeData
                    {
                        u = nodeB.id,
                        v = nodeA.id,
                        time = time,
                        hazard = hazard,
                        fuel = fuel
                    });
                }
            }
            
            return edges;
        }
        
        /// <summary>
        /// 计算边的危险值（沿边采样，累加NPC和陨石的威胁）
        /// </summary>
        private float CalculateEdgeHazard(Vector2 start, Vector2 end)
        {
            float totalHazard = 0f;
            
            // 沿边采样
            for (int i = 0; i <= edgeSampleCount; i++)
            {
                float t = (float)i / edgeSampleCount;
                Vector2 samplePoint = Vector2.Lerp(start, end, t);
                
                // NPC威胁
                foreach (Transform npc in npcShips)
                {
                    if (npc == null) continue;
                    
                    float dist = Vector2.Distance(samplePoint, (Vector2)npc.position);
                    if (dist < npcThreatRadius)
                    {
                        // 距离越近，威胁越大（反比关系）
                        float threat = (1f - dist / npcThreatRadius) * npcThreatWeight;
                        totalHazard += threat;
                    }
                }
                
                // 陨石威胁
                foreach (Transform obs in obstacles)
                {
                    if (obs == null) continue;
                    
                    float dist = Vector2.Distance(samplePoint, (Vector2)obs.position);
                    if (dist < obstacleThreatRadius)
                    {
                        float threat = (1f - dist / obstacleThreatRadius) * obstacleThreatWeight;
                        totalHazard += threat;
                    }
                }
            }
            
            // 归一化到 [0, 1]
            float maxPossibleHazard = edgeSampleCount * (npcShips.Count * npcThreatWeight + obstacles.Count * obstacleThreatWeight);
            if (maxPossibleHazard > 0)
            {
                totalHazard = Mathf.Clamp01(totalHazard / maxPossibleHazard);
            }
            
            return totalHazard;
        }
        
        /// <summary>
        /// 在Scene视图中可视化节点和边
        /// </summary>
        private void OnDrawGizmosSelected()
        {
            // 绘制节点
            Gizmos.color = Color.green;
            if (playerShip != null)
                Gizmos.DrawWireSphere(playerShip.position, 1f);
            
            Gizmos.color = Color.red;
            if (destination != null)
                Gizmos.DrawWireSphere(destination.position, 1f);
            
            Gizmos.color = Color.cyan;
            foreach (var station in stations)
            {
                if (station != null)
                    Gizmos.DrawWireSphere(station.position, 0.8f);
            }
            
            Gizmos.color = Color.yellow;
            foreach (var planet in planets)
            {
                if (planet != null)
                    Gizmos.DrawWireSphere(planet.position, 0.8f);
            }
            
            // 绘制NPC威胁范围
            Gizmos.color = new Color(1f, 0f, 0f, 0.2f);
            foreach (var npc in npcShips)
            {
                if (npc != null)
                    Gizmos.DrawSphere(npc.position, npcThreatRadius);
            }
            
            // 绘制陨石威胁范围
            Gizmos.color = new Color(1f, 0.5f, 0f, 0.2f);
            foreach (var obs in obstacles)
            {
                if (obs != null)
                    Gizmos.DrawSphere(obs.position, obstacleThreatRadius);
            }
        }
    }
}