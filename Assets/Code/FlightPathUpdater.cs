using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlightPathUpdater : MonoBehaviour
{
    public Transform ship;
    public Transform destination;
    public Transform station1;
    
    // 箭头预制体引用
    public GameObject arrowPrefab;
    
    // 箭头游戏对象
    private GameObject destinationArrow;
    private GameObject stationArrow;
    
    // 颜色设置
    public Color destinationColor = Color.green;
    public Color stationColor = Color.red;
    public Color pathColor = Color.white;
    
    // 设置箭头与飞船的距离
    public float arrowDistance = 1000.0f;
    
    // 线条设置
    public bool showLines = true;
    private LineRenderer lineRenderer;
    public Material pathLineMaterial;
    
    // 用户飞船脚本引用
    private Code.UserShip.UserShip userShipScript;

    void Start()
    {
        // 获取LineRenderer组件
        lineRenderer = GetComponent<LineRenderer>();
        if (lineRenderer != null && showLines)
        {
            lineRenderer.positionCount = 2;
            lineRenderer.startWidth = 0.1f;
            lineRenderer.endWidth = 0.1f;
            lineRenderer.startColor = pathColor;
            lineRenderer.endColor = pathColor;
            
            if (pathLineMaterial != null)
            {
                lineRenderer.material = pathLineMaterial;
            }
        }
        
        // 获取UserShip脚本
        if (ship != null)
        {
            userShipScript = ship.GetComponent<Code.UserShip.UserShip>();
        }
        
        // 创建箭头实例
        if (arrowPrefab != null)
        {
            // 创建目的地箭头
            destinationArrow = Instantiate(arrowPrefab, Vector3.zero, Quaternion.identity);
            destinationArrow.name = "DestinationArrow";
            SpriteRenderer destRenderer = destinationArrow.GetComponent<SpriteRenderer>();
            if (destRenderer != null)
            {
                destRenderer.sortingOrder = 10;
                destinationArrow.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
                destRenderer.color = new Color(destinationColor.r, destinationColor.g, destinationColor.b, 1.0f);
            }
            
            // 创建空间站箭头
            stationArrow = Instantiate(arrowPrefab, Vector3.zero, Quaternion.identity);
            stationArrow.name = "StationArrow";
            SpriteRenderer stationRenderer = stationArrow.GetComponent<SpriteRenderer>();
            if (stationRenderer != null)
            {
                stationRenderer.sortingOrder = 10;
                stationRenderer.color = new Color(stationColor.r, stationColor.g, stationColor.b, 1.0f);
                stationArrow.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
            }
        }
    }

    void Update()
    {
        if (ship == null) return;
        
        // 更新目的地箭头
        UpdateArrow(destinationArrow, destination, destinationColor);
        
        // 更新空间站箭头
        UpdateArrow(stationArrow, station1, stationColor);
        
        // 更新路径线
        if (showLines && lineRenderer != null && userShipScript != null)
        {
            UpdatePathLine();
        }
    }
    
    void UpdateArrow(GameObject arrow, Transform target, Color color)
    {
        if (arrow == null || target == null)
        {
            if (arrow != null) arrow.SetActive(false);
            return;
        }
        
        // 计算方向和距离
        Vector3 direction = (target.position - ship.position).normalized;
        float distance = Vector3.Distance(ship.position, target.position);
        
        // 设置箭头位置
        // 设置最小距离为5，但不超过目标
        float actualDistance = Mathf.Min(Mathf.Max(5f, arrowDistance), distance * 0.9f);
        arrow.transform.position = ship.position + direction * actualDistance;
        
        // 设置箭头旋转（指向目标）
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        arrow.transform.rotation = Quaternion.Euler(0, 0, angle);
        
        // 确保箭头可见
        arrow.SetActive(true);
    }
    
    void UpdatePathLine()
    {
        // 使用反射获取UserShip的targetPosition和isMoving
        System.Reflection.FieldInfo targetPositionField = typeof(Code.UserShip.UserShip).GetField("targetPosition", 
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            
        System.Reflection.FieldInfo isMovingField = typeof(Code.UserShip.UserShip).GetField("isMoving", 
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            
        if (targetPositionField != null && isMovingField != null)
        {
            Vector2 targetPosition = (Vector2)targetPositionField.GetValue(userShipScript);
            bool isMoving = (bool)isMovingField.GetValue(userShipScript);
            
            if (isMoving)
            {
                lineRenderer.enabled = true;
                lineRenderer.SetPosition(0, ship.position);
                lineRenderer.SetPosition(1, new Vector3(targetPosition.x, targetPosition.y, 0));
            }
            else
            {
                lineRenderer.enabled = false;
            }
        }
    }
}