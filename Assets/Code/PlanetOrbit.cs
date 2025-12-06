using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlanetOrbit : MonoBehaviour
{
    private float orbitRadius;
    private float orbitSpeed;
    private Vector3 center;

    public void Initialize(float radius, float speed)
    {
        orbitRadius = radius;
        orbitSpeed = speed;
        center = transform.position;
    }

    private void Update()
    {
        transform.RotateAround(center, Vector3.forward, orbitSpeed * Time.deltaTime);
    }
}