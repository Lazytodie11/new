using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Code.NPCShip
{
    public class NPCShipPatrol : MonoBehaviour
    {
        public Transform[] waypoints;  // 存储路径点
        public float speed = 3f;        // 飞船移动速度
        public float rotationSpeed = 5f; // 旋转速度

        private int currentWaypointIndex = 0;

        void Update()
        {
            if (waypoints.Length == 0) return;

            // 获取当前目标路径点
            Transform targetWaypoint = waypoints[currentWaypointIndex];

            // 计算方向
            Vector2 direction = (targetWaypoint.position - transform.position).normalized;

            // 计算目标旋转角度
            float targetAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
            Quaternion targetRotation = Quaternion.Euler(0, 0, targetAngle);

            // 让飞船平滑旋转到目标角度
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

            // 移动飞船
            transform.position += (Vector3)direction * speed * Time.deltaTime;

            // 检测是否到达目标路径点
            if (Vector2.Distance(transform.position, targetWaypoint.position) < 0.2f)
            {
                currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Length;
            }
        }
    }
}
