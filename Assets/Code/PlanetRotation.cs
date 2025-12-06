using UnityEngine;

public class PlanetRotation : MonoBehaviour
{
    public float rotationSpeed = 50f; // 默认旋转速度

    private void Update()
    {
        transform.Rotate(0f, 0f, rotationSpeed * Time.deltaTime);
    }
}