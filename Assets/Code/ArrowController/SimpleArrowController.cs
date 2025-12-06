using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SimpleArrowController : MonoBehaviour
{
    public Transform ship;
    public Transform target;
    public float arrowDistance = 1.5f;
    
    void Update()
    {
        if (ship == null || target == null) return;
        
        // 计算方向和距离
        Vector3 direction = (target.position - ship.position).normalized;
        
        // 设置箭头位置
        transform.position = ship.position + direction * arrowDistance;
        
        // 设置箭头旋转
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }
}