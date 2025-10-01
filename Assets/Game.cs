using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject dice;
    [SerializeField] private GameObject centerBones;
    [SerializeField] private int bonesCount = 2;
    private bool resultsChecked = false;
    private int points = 0;

    private List<DiceScript> bones = new List<DiceScript>();

    private void CheckDiceResults()
    {
        foreach (var bone in bones)
        {
            var point = bone.CurentSide;
            points += point;
            Debug.Log($"Очки :{point}");
        }
        Debug.Log($"Сумма:{points}");
    }

    private bool AllDiceStopped()
    {
        foreach (var bone in bones)
        {
            if (bone.IsRest == false)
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
            var position = new Vector3(centerBones.transform.position.x + randomX,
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
            var d6 = cube.AddComponent<DiceScript>();
            bones.Add(d6);
        }
    }

    private void Awake()
    {
        CreateCubes();
    }

    private void Update()
    {
        if (!resultsChecked && AllDiceStopped())
        {
            CheckDiceResults();
            resultsChecked = true;
            Debug.Log($"конец");
        }
    }
}
