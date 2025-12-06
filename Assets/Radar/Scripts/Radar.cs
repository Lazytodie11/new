using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Code.NPCShip;
using Code.SpaceStation;  // for SpaceStation
using Code.GameEnd;       // for Destination

public class Radar : MonoBehaviour
{
    [SerializeField] private RectTransform radarContent; // 雷达 UI 容器
    [SerializeField] private RectTransform radarPingPrefab; // 敌人 Ping 预制体
    [SerializeField] private float radarRange = 150f; // 侦测范围
    [SerializeField] private LayerMask enemyLayerMask; // 只检测敌人层级
    [SerializeField] private Vector2 radarSize = new Vector2(8.5f, 8.5f); // 适配 `World Space` 尺寸
    [SerializeField] private RectTransform stationPingPrefab;     // 用于 SpaceStation 的 Ping
    [SerializeField] private RectTransform destinationPingPrefab; // 用于 Destination 的 Ping


    private Transform playerTransform;
    private List<RectTransform> activePings = new List<RectTransform>();

    private void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("userShip");
        if (player != null)
        {
            playerTransform = player.transform;
        }
        else
        {
            Debug.LogError("⚠️ 未找到玩家飞船！请确保 Tag 设为 'userShip'!");
        }
    }

    private void Update()
    {
        if (playerTransform == null) return;

        // 清除旧的 Radar Pings
        foreach (var ping in activePings)
        {
            Destroy(ping.gameObject);
        }
        activePings.Clear();

        // 查找所有带有 NPCShip 组件的敌人
        NPCShip[] enemies = FindObjectsOfType<NPCShip>();
        foreach (NPCShip enemy in enemies)
        {
            Vector2 radarPos = (Vector2)(enemy.transform.position - playerTransform.position);
            float distance = radarPos.magnitude;

            // **如果敌人超出雷达范围，将其固定在雷达边缘**
            if (distance > radarRange)
            {
                radarPos = radarPos.normalized * radarRange; // 归一化并缩放到最大半径
            }

            // **将世界坐标转换为雷达 UI 坐标**
            radarPos /= radarRange; // 归一化到 [-1,1] 范围
            radarPos.x *= (radarSize.x / 2f); // **适配 `World Space` 的 `8.5x8.5` 大小**
            radarPos.y *= (radarSize.y / 2f);

            // **确保不超出雷达 UI 的边界**
            float maxRadiusX = radarSize.x / 2f;
            float maxRadiusY = radarSize.y / 2f;
            radarPos.x = Mathf.Clamp(radarPos.x, -maxRadiusX, maxRadiusX);
            radarPos.y = Mathf.Clamp(radarPos.y, -maxRadiusY, maxRadiusY);

            // 创建 RadarPing
            RectTransform ping = Instantiate(radarPingPrefab, radarContent);
            ping.anchoredPosition = radarPos;
            activePings.Add(ping);

            // 设定颜色（红色表示敌人）
            Image pingImage = ping.GetComponent<Image>();
            pingImage.color = Color.red;
        }

        // 3. 显示所有 SpaceStation
        SpaceStation[] stations = FindObjectsOfType<SpaceStation>();
        foreach (var station in stations)
        {
            Vector2 dir = (Vector2)(station.transform.position - playerTransform.position);
            float dist = dir.magnitude;
            if (dist > radarRange) dir = dir.normalized * radarRange;
            dir /= radarRange;
            dir.x *= radarSize.x / 2f;
            dir.y *= radarSize.y / 2f;
            dir.x = Mathf.Clamp(dir.x, -radarSize.x/2f, radarSize.x/2f);
            dir.y = Mathf.Clamp(dir.y, -radarSize.y/2f, radarSize.y/2f);

            var ping = Instantiate(stationPingPrefab, radarContent);
            ping.anchoredPosition = dir;
            activePings.Add(ping);
        }

        // 4. 显示所有 Destination
        Destination[] destinations = FindObjectsOfType<Destination>();
        foreach (var dest in destinations)
        {
            Vector2 dir = (Vector2)(dest.transform.position - playerTransform.position);
            float dist = dir.magnitude;
            if (dist > radarRange) dir = dir.normalized * radarRange;
            dir /= radarRange;
            dir.x *= radarSize.x / 2f;
            dir.y *= radarSize.y / 2f;
            dir.x = Mathf.Clamp(dir.x, -radarSize.x/2f, radarSize.x/2f);
            dir.y = Mathf.Clamp(dir.y, -radarSize.y/2f, radarSize.y/2f);

            var ping = Instantiate(destinationPingPrefab, radarContent);
            ping.anchoredPosition = dir;
            activePings.Add(ping);
        }
    }
}