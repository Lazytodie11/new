using UnityEngine;

namespace Code
{
    public class ScreenShake : MonoBehaviour
    {
        public static ScreenShake instance;

        [Header("跟随设置")]
        public Transform target; // 飞船
        public float followSpeed = 5f;

        [Header("震动参数")]
        private float shakeDuration = 0f;
        private float shakeMagnitude = 0.1f;
        [SerializeField] private float dampingSpeed = 0.5f; // 降低衰减速度，让抖动持续更长
        [SerializeField] private float rotationIntensity = 0.3f; // 添加旋转抖动

        private Vector3 shakeOffset = Vector3.zero;
        private float rotationOffset = 0f;
        private Vector3 originalRotation;

        void Awake()
        {
            instance = this;
            originalRotation = transform.eulerAngles;
        }

        void LateUpdate()
        {
            if (target == null) return;

            // === 1. 计算震动偏移 ===
            if (shakeDuration > 0)
            {
                // 使用分别的X和Y方向抖动，增加随机性
                float xOffset = Random.Range(-1f, 1f) * shakeMagnitude;
                float yOffset = Random.Range(-1f, 1f) * shakeMagnitude;
                shakeOffset = new Vector3(xOffset, yOffset, 0);
                
                // 添加旋转抖动
                rotationOffset = Random.Range(-1f, 1f) * rotationIntensity;

                shakeDuration -= Time.deltaTime * dampingSpeed;
            }
            else
            {
                shakeOffset = Vector3.zero;
                rotationOffset = 0f;
                // 重置为原始旋转
                transform.eulerAngles = originalRotation;
            }

            // === 2. 设置摄像机位置：飞船 + 偏移 ===
            Vector3 followPos = new Vector3(target.position.x, target.position.y, transform.position.z);
            Vector3 desiredPosition = Vector3.Lerp(transform.position, followPos + shakeOffset, followSpeed * Time.deltaTime);
            
            // 获取正交相机参数
            Camera cam = GetComponent<Camera>();
            if (cam != null && cam.orthographic)
            {
                float cameraHalfHeight = cam.orthographicSize;
                float cameraHalfWidth = cameraHalfHeight * cam.aspect;
        
                // 设置边界（使用与CameraFollow相同的边界值）
                CameraFollow cameraFollow = GetComponent<CameraFollow>();
                float minX = cameraFollow.minX;
                float maxX = cameraFollow.maxX;
                float minY = cameraFollow.minY;
                float maxY = cameraFollow.maxY;
        
                // 计算考虑相机视野的边界
                float boundMinX = minX + cameraHalfWidth;
                float boundMaxX = maxX - cameraHalfWidth;
                float boundMinY = minY + cameraHalfHeight;
                float boundMaxY = maxY - cameraHalfHeight;
        
                // 应用边界限制
                desiredPosition.x = Mathf.Clamp(desiredPosition.x, boundMinX, boundMaxX);
                desiredPosition.y = Mathf.Clamp(desiredPosition.y, boundMinY, boundMaxY);
            }
    
            // 应用最终位置
            transform.position = desiredPosition;
            
            // 应用旋转抖动
            if (shakeDuration > 0)
            {
                Vector3 rotationShake = originalRotation;
                rotationShake.z += rotationOffset;
                transform.eulerAngles = rotationShake;
            }
        }

        public void TriggerShake(float duration = 0.5f, float magnitude = 1.5f)
        {
            shakeDuration = duration;
            shakeMagnitude = magnitude;
        }
    }
}