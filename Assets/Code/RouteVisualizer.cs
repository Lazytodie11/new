using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;

namespace Code.RouteOptimization
{
    /// <summary>
    /// 读取 route.json 并在游戏中可视化最优路径
    /// </summary>
    public class RouteVisualizer : MonoBehaviour
    {
        [Header("可视化设置")]
        public Color pathColor = Color.green;
        public float pathWidth = 0.5f;
        public bool showNodeLabels = true;
        
        [Header("路径文件")]
        public string routeFileName = "route.json";
        
        private LineRenderer lineRenderer;
        private List<GameObject> nodeMarkers = new List<GameObject>();
        private RouteData routeData;
        
        // 数据结构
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
        private class RouteData
        {
            public string[] optimal_path;
            public float total_time;
            public float total_risk;
            public float total_fuel;
            public float alpha;
            public float beta;
            public NodeData[] nodes;
            public EdgeData[] edges;
        }
        
        void Start()
        {
            SetupLineRenderer();
            LoadAndVisualize();
        }
        
        private void SetupLineRenderer()
        {
            lineRenderer = gameObject.GetComponent<LineRenderer>();
            if (lineRenderer == null)
            {
                lineRenderer = gameObject.AddComponent<LineRenderer>();
            }
            
            lineRenderer.startWidth = pathWidth;
            lineRenderer.endWidth = pathWidth;
            lineRenderer.startColor = pathColor;
            lineRenderer.endColor = pathColor;
            lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
            lineRenderer.sortingOrder = 10;
        }
        
        [ContextMenu("Load and Visualize Route")]
        public void LoadAndVisualize()
        {
            string path = Path.Combine(Application.streamingAssetsPath, routeFileName);
            
            if (!File.Exists(path))
            {
                Debug.LogError($"找不到路径文件: {path}");
                return;
            }
            
            try
            {
                string json = File.ReadAllText(path);
                routeData = JsonUtility.FromJson<RouteData>(json);
                
                Debug.Log($"已加载路径: {string.Join(" → ", routeData.optimal_path)}");
                Debug.Log($"总时间: {routeData.total_time:F2}, 总风险: {routeData.total_risk:F4}");
                
                DrawPath();
            }
            catch (Exception e)
            {
                Debug.LogError($"加载路径失败: {e.Message}");
            }
        }
        
        private void DrawPath()
        {
            if (routeData == null || routeData.optimal_path == null) return;
            
            // 清除旧的标记
            foreach (var marker in nodeMarkers)
            {
                if (marker != null) Destroy(marker);
            }
            nodeMarkers.Clear();
            
            // 建立节点位置字典
            Dictionary<string, Vector3> nodePositions = new Dictionary<string, Vector3>();
            foreach (var node in routeData.nodes)
            {
                nodePositions[node.id] = new Vector3(node.x, node.y, 0);
            }
            
            // 设置 LineRenderer 的点
            List<Vector3> pathPoints = new List<Vector3>();
            foreach (string nodeId in routeData.optimal_path)
            {
                if (nodePositions.ContainsKey(nodeId))
                {
                    pathPoints.Add(nodePositions[nodeId]);
                }
            }
            
            lineRenderer.positionCount = pathPoints.Count;
            lineRenderer.SetPositions(pathPoints.ToArray());
            
            // 创建节点标记
            if (showNodeLabels)
            {
                for (int i = 0; i < routeData.optimal_path.Length; i++)
                {
                    string nodeId = routeData.optimal_path[i];
                    if (nodePositions.ContainsKey(nodeId))
                    {
                        CreateNodeMarker(nodeId, nodePositions[nodeId], i);
                    }
                }
            }
            
            Debug.Log($"路径可视化完成，共 {pathPoints.Count} 个节点");
        }
        
        private void CreateNodeMarker(string nodeId, Vector3 position, int index)
        {
            // 创建一个简单的标记
            GameObject marker = new GameObject($"PathNode_{index}_{nodeId}");
            marker.transform.position = position;
            marker.transform.SetParent(transform);
            
            // 添加一个圆形精灵（如果没有，用 Gizmo 代替）
            SpriteRenderer sr = marker.AddComponent<SpriteRenderer>();
            sr.sprite = CreateCircleSprite();
            sr.color = index == 0 ? Color.green : 
                       index == routeData.optimal_path.Length - 1 ? Color.red : 
                       Color.yellow;
            sr.sortingOrder = 11;
            marker.transform.localScale = Vector3.one * 3f;
            
            nodeMarkers.Add(marker);
        }
        
        private Sprite CreateCircleSprite()
        {
            int size = 32;
            Texture2D texture = new Texture2D(size, size);
            
            float radius = size / 2f;
            Vector2 center = new Vector2(radius, radius);
            
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dist = Vector2.Distance(new Vector2(x, y), center);
                    if (dist < radius - 1)
                    {
                        texture.SetPixel(x, y, Color.white);
                    }
                    else if (dist < radius)
                    {
                        texture.SetPixel(x, y, new Color(1, 1, 1, 0.5f));
                    }
                    else
                    {
                        texture.SetPixel(x, y, Color.clear);
                    }
                }
            }
            
            texture.Apply();
            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
        }
        
        // 在 Scene 视图中也显示路径
        private void OnDrawGizmos()
        {
            if (routeData == null || routeData.optimal_path == null) return;
            
            Dictionary<string, Vector3> nodePositions = new Dictionary<string, Vector3>();
            foreach (var node in routeData.nodes)
            {
                nodePositions[node.id] = new Vector3(node.x, node.y, 0);
            }
            
            Gizmos.color = pathColor;
            for (int i = 0; i < routeData.optimal_path.Length - 1; i++)
            {
                string from = routeData.optimal_path[i];
                string to = routeData.optimal_path[i + 1];
                
                if (nodePositions.ContainsKey(from) && nodePositions.ContainsKey(to))
                {
                    Gizmos.DrawLine(nodePositions[from], nodePositions[to]);
                }
            }
            
            // 绘制节点
            for (int i = 0; i < routeData.optimal_path.Length; i++)
            {
                string nodeId = routeData.optimal_path[i];
                if (nodePositions.ContainsKey(nodeId))
                {
                    Gizmos.color = i == 0 ? Color.green : 
                                   i == routeData.optimal_path.Length - 1 ? Color.red : 
                                   Color.yellow;
                    Gizmos.DrawSphere(nodePositions[nodeId], 2f);
                }
            }
        }
    }
}