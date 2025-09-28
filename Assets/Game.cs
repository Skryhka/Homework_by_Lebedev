using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject dice;
    [SerializeField] private GameObject centerBones;
    [SerializeField] private int bonesCount = 2;
    [SerializeField] private float speedThreshold = 0.1f;
    [SerializeField] private float sideThreshold = 0.95f;
    private bool resultsChecked = false;


    public List<GameObject> bones = new List<GameObject>();

    private IEnumerator CheckDiceResults()
    {
        yield return new WaitUntil(AllDiceStopped);

        foreach (var bone in bones)
        {
            var point = GetUpwardSide(bone);
            Debug.Log($"Очки {point}");
        }
    }

    private bool AllDiceStopped()
    {
        foreach (var bone in bones)
        {
            var rb = bone.GetComponent<Rigidbody>();
            if (rb != null && !IsBodyAtRest(rb))
            {
                return false; 
            }
        }
        return true; 
    }

    private void CreateCubes()
    {
        for (var i = 0; i < bonesCount; i++)
        {
            float randomX = Random.Range(-2f, 2f);
            float randomZ = Random.Range(-2f, 2f);
            var position = new Vector3 (centerBones.transform.position.x + randomX,
                centerBones.transform.position.y, 
                centerBones.transform.position.z + randomZ);

            var randomEuler = new Vector3(
                Random.Range(0, 360),
                Random.Range(0, 360),
                Random.Range(0, 360)
            );
            var cube = Instantiate(dice, position, Quaternion.Euler(randomEuler));

            var rb = cube.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.AddForce(Random.insideUnitSphere * 5f, ForceMode.Impulse);
            } 

            bones.Add(cube);
        }
    }

    private void Awake()
    {
        CreateCubes();
    }

    private void Update()
    {
        if (resultsChecked == false)
        {
            StartCoroutine(CheckDiceResults());
            resultsChecked = true;
            Debug.Log($"конец");
        }
    }

    public bool IsBodyAtRest(Rigidbody rb)
    {
        return rb.linearVelocity.magnitude < speedThreshold;
    }
}
