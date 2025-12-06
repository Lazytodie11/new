using UnityEngine;

public class KeepUpright : MonoBehaviour
{
    public Transform target; // 目标飞船
    private Vector3 offset = new Vector3(0, 1.2f, 0); // 血条偏移量

    void LateUpdate()
    {
        if (target != null)
        {
            transform.position = target.position + offset; // 让血条跟随飞船移动
        }
        transform.rotation = Quaternion.identity; // 让血条始终水平
    }
}