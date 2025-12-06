using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Code
{
    public class CameraFollow : MonoBehaviour
    {
        public Transform target;          
        public Vector3 offset = new Vector3(0, 1f, -10f); 
        
        public float smoothSpeed = 5.0f;  
        public float minDistance = 0.1f; 
        
        public bool useBoundaries = true;
        public float minX;
        public float maxX;
        public float minY;
        public float maxY;

        private Vector3 velocity = Vector3.zero;
        private Camera cam;
        private float cameraHalfHeight;
        private float cameraHalfWidth;

        void Start()
        {
            // 检查是否已设置目标
            if (target == null)
            {
                Debug.LogWarning("Camera Follow: No target assigned! Please assign your ship to the target field.");
                var ship = FindObjectOfType<Code.UserShip.UserShip>();
                if (ship != null)
                {
                    target = ship.transform;
                    Debug.Log("Camera Follow: Automatically found and assigned ship as target.");
                }
            }

            // 确保Z轴偏移是负数（相机需要在物体后面）
            if (offset.z >= 0)
            {
                offset.z = -10f;
            }
            
            // 获取相机组件
            cam = GetComponent<Camera>();
            if (cam != null && cam.orthographic)
            {
                // 计算相机视野的一半高度
                cameraHalfHeight = cam.orthographicSize;
                // 计算相机视野的一半宽度
                cameraHalfWidth = cameraHalfHeight * cam.aspect;
                
                Debug.Log($"相机视野大小: 宽度={cameraHalfWidth*2}, 高度={cameraHalfHeight*2}");
            }
        }
        
        void FixedUpdate()
        {
            if (!target) return;
            
            Vector3 desiredPosition = target.position + offset;
            
            if (useBoundaries && cam != null && cam.orthographic)
            {
                // 考虑相机视野大小来限制位置
                float boundMinX = minX + cameraHalfWidth;
                float boundMaxX = maxX - cameraHalfWidth;
                float boundMinY = minY + cameraHalfHeight;
                float boundMaxY = maxY - cameraHalfHeight;
                
                // 确保边界有效（最小值小于最大值）
                if (boundMinX > boundMaxX)
                {
                    float mid = (minX + maxX) / 2;
                    boundMinX = boundMaxX = mid;
                    Debug.LogWarning("X轴边界太窄，无法容纳相机视野宽度！已将相机限制在中心点。");
                }
                
                if (boundMinY > boundMaxY)
                {
                    float mid = (minY + maxY) / 2;
                    boundMinY = boundMaxY = mid;
                    Debug.LogWarning("Y轴边界太窄，无法容纳相机视野高度！已将相机限制在中心点。");
                }
                
                // 应用边界限制
                desiredPosition.x = Mathf.Clamp(desiredPosition.x, boundMinX, boundMaxX);
                desiredPosition.y = Mathf.Clamp(desiredPosition.y, boundMinY, boundMaxY);
            }
            
            float distance = Vector3.Distance(transform.position, desiredPosition);
            
            if (distance > minDistance)
            {
                Vector3 smoothedPosition = Vector3.SmoothDamp(
                    transform.position,
                    desiredPosition,
                    ref velocity,
                    1f / smoothSpeed
                );
                
                transform.position = new Vector3(
                    smoothedPosition.x,
                    smoothedPosition.y,
                    offset.z
                );
            }
        }
        
        // 用于判断地图边界
        // void OnDrawGizmos()
        // {
        //     if (useBoundaries)
        //     {
        //         // 绘制外部边界
        //         Gizmos.color = Color.yellow;
        //         Gizmos.DrawWireCube(
        //             new Vector3((minX + maxX) / 2, (minY + maxY) / 2, 0),
        //             new Vector3(maxX - minX, maxY - minY, 0)
        //         );
        //         
        //         // 如果相机已初始化，绘制内部边界（考虑相机视野）
        //         if (cam != null && cam.orthographic)
        //         {
        //             float halfHeight = cam.orthographicSize;
        //             float halfWidth = halfHeight * cam.aspect;
        //             
        //             float boundMinX = minX + halfWidth;
        //             float boundMaxX = maxX - halfWidth;
        //             float boundMinY = minY + halfHeight;
        //             float boundMaxY = maxY - halfHeight;
        //             
        //             // 确保边界有效
        //             if (boundMinX <= boundMaxX && boundMinY <= boundMaxY)
        //             {
        //                 Gizmos.color = Color.green;
        //                 Gizmos.DrawWireCube(
        //                     new Vector3((boundMinX + boundMaxX) / 2, (boundMinY + boundMaxY) / 2, 0),
        //                     new Vector3(boundMaxX - boundMinX, boundMaxY - boundMinY, 0)
        //                 );
        //             }
        //         }
        //     }
        // }
    }
}