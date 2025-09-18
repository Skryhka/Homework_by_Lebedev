using UnityEngine;
using System.Collections.Generic;

public class CubeManager : MonoBehaviour
{
    public GameObject cubePrefab;
    public GameObject axesOfRotation;
    public int cubeCount = 3;
    public float radius = 2f;
    public float rotationSpeed = 30f;

    private Vector3 centerPosition;
    private List<GameObject> cubes = new List<GameObject>();
    private float currentAngle = 0f;

    void Awake()
    {
        centerPosition = axesOfRotation.transform.position;

        for (int i = 0; i < cubeCount; i++)
        {
            float angle = 2 * Mathf.PI * i / cubeCount;
            float x = centerPosition.x + radius * Mathf.Cos(angle);
            float z = centerPosition.z + radius * Mathf.Sin(angle); 
            Vector3 position = new Vector3(x, centerPosition.y, z);

            GameObject cube = Instantiate(cubePrefab, position, Quaternion.identity);
            cubes.Add(cube);
        }
    }

    void Update()
    {
        currentAngle += rotationSpeed * Time.deltaTime * Mathf.Deg2Rad;

        for (int i = 0; i < cubes.Count; i++)
        {
            float angle = 2 * Mathf.PI * i / cubeCount + currentAngle;
            float x = centerPosition.x + radius * Mathf.Cos(angle);
            float z = centerPosition.z + radius * Mathf.Sin(angle); 
            Vector3 position = new Vector3(x, centerPosition.y, z);

            cubes[i].transform.position = position;
        }
    }
}