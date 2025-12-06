using System.Collections;
using UnityEngine;

namespace Code.obstacle
{
    public class AsteroidSpawner : MonoBehaviour
    {
        // 所有生成点
        public Transform[] topSpawnPoints;    // 上方生成点
        public Transform[] rightSpawnPoints;  // 右侧生成点
        public Transform[] bottomSpawnPoints; // 下方生成点
        public Transform[] leftSpawnPoints;   // 左侧生成点
    
        // 小行星预制体
        public GameObject[] asteroidPrefabs;
    
        // 生成参数
        public float spawnInterval;       // 平均生成间隔
        public float minSpeed;            // 最小速度
        public float maxSpeed;            // 最大速度
        public float minScale;          // 最小缩放
        public float maxScale;          // 最大缩放
        public float minRotationSpeed;  // 最小旋转速度
        public float maxRotationSpeed;   // 最大旋转速度
    
        // 地图中心位置
        public Vector2 mapCenter = Vector2.zero;
    
        // 目标区域半径（中心点附近的随机区域）
        public float targetRadius = 3f;
    
        private void Start()
        {
            // 开始生成小行星
            StartCoroutine(SpawnAsteroids());
        }
    
        private IEnumerator SpawnAsteroids()
        {
            while (true)
            {
                // 随机等待时间
                yield return new WaitForSeconds(Random.Range(spawnInterval * 0.7f, spawnInterval * 1.3f));
            
                // 生成小行星
                SpawnAsteroid();
            }
        }
    
        private void SpawnAsteroid()
        {
            // 随机选择生成方向 (0=上, 1=右, 2=下, 3=左)
            int direction = Random.Range(0, 4);
            Transform spawnPoint = null;
        
            // 根据选择的方向获取随机生成点
            switch (direction)
            {
                case 0: // 上方
                    if (topSpawnPoints.Length > 0)
                        spawnPoint = topSpawnPoints[Random.Range(0, topSpawnPoints.Length)];
                    break;
                case 1: // 右侧
                    if (rightSpawnPoints.Length > 0)
                        spawnPoint = rightSpawnPoints[Random.Range(0, rightSpawnPoints.Length)];
                    break;
                case 2: // 下方
                    if (bottomSpawnPoints.Length > 0)
                        spawnPoint = bottomSpawnPoints[Random.Range(0, bottomSpawnPoints.Length)];
                    break;
                case 3: // 左侧
                    if (leftSpawnPoints.Length > 0)
                        spawnPoint = leftSpawnPoints[Random.Range(0, leftSpawnPoints.Length)];
                    break;
            }
        
            // 如果没有找到生成点，尝试其他方向
            if (spawnPoint == null)
            {
                return;
            }
            
        
            // 随机选择小行星预制体
            GameObject asteroidPrefab = asteroidPrefabs[Random.Range(0, asteroidPrefabs.Length)];
        
            // 实例化小行星
            GameObject asteroid = Instantiate(asteroidPrefab, spawnPoint.position, Quaternion.identity);
        
            // 添加随机旋转和缩放
            asteroid.transform.rotation = Quaternion.Euler(0, 0, Random.Range(0, 360));
            float scale = Random.Range(minScale, maxScale);
            asteroid.transform.localScale = new Vector3(scale, scale, 1);
            
            // 获取Obstacle组件并设置低生命值
            Obstacle.Obstacle obstacleComponent = asteroid.GetComponent<Obstacle.Obstacle>();
            if (obstacleComponent != null)
            {
                // 对动态生成的陨石设置较低的生命值
                obstacleComponent.maxHealth = 20;
                obstacleComponent.currentHealth = 20;
            }
        
            // 获取刚体组件并设置速度
            Rigidbody2D rb = asteroid.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                // 计算目标点（地图中心附近的随机点）
                Vector2 targetPoint = mapCenter + Random.insideUnitCircle * targetRadius;
                
                // 计算移动方向
                Vector2 moveDirection = (targetPoint - (Vector2)spawnPoint.position).normalized;
                
                // 设置随机速度
                float speed = Random.Range(minSpeed, maxSpeed);
                
                // 应用速度
                rb.velocity = moveDirection * speed;
            }
        
            // 添加自转组件
            AsteroidRotation rotationComponent = asteroid.GetComponent<AsteroidRotation>();
            if (rotationComponent == null)
            {
                rotationComponent = asteroid.AddComponent<AsteroidRotation>();
                rotationComponent.rotationSpeed = Random.Range(minRotationSpeed, maxRotationSpeed);
            }
            else
            {
                rotationComponent.rotationSpeed = Random.Range(minRotationSpeed, maxRotationSpeed);
            }
        }
    }

    // 小行星自转组件
    public class AsteroidRotation : MonoBehaviour
    {
        public float rotationSpeed = 30f;
    
        void Update()
        {
            transform.Rotate(0, 0, rotationSpeed * Time.deltaTime);
        }
    }
}