using System;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class GameControler : MonoBehaviour
{
    [SerializeField] private GameObject dice;
    [SerializeField] private GameObject centerBones;
    [SerializeField] private int countOfBones = 2;
    public static event Action<string> CheckDiceCountResults;
    public static event Action<GameResult> CheckDiceResult;

    private List<DiceScript> bonesDiceScripts = new List<DiceScript>();
    private List<GameObject> bonesGameObjects = new List<GameObject>();
    private bool checkDelayPassed = false;
    private int points = 0;
    private string pointsLine = "";

    private GameResult result = GameResult.None;

    [SerializeField] private int countOfWin;
    [SerializeField] private int countOfDraw;

    private IEnumerator DelayBeforeCheck()
    {
        yield return new WaitForSeconds(2f);
        checkDelayPassed = true;
    }

    public int CountOfBones
    {
        get => countOfBones;
        set
        {
            countOfBones = value;
        }
    }

    public int CountOfWin
    {
        get => countOfWin;
        set
        {
            countOfWin = value;
        }
    }

    public int CountOfDraw
    {
        get => countOfDraw;
        set
        {
            countOfDraw = value;
        }
    }

    private void CalculateResults()
    {
        foreach (var bone in bonesDiceScripts)
        {
            var point = bone.CurentSide;
            points += point;
        }
        pointsLine += $"Ñóììà: {points}";
        result = DetermineGameResult();

        CheckDiceResult?.Invoke(result);
        CheckDiceCountResults?.Invoke(pointsLine);
    }


    private GameResult DetermineGameResult()
    {
        if (points == CountOfDraw)
            return GameResult.Draw;
        else if (points >= CountOfWin)
            return GameResult.Win;
        else
            return GameResult.Lose;
    }

    private bool AllDiceStopped()
    {
        foreach (var bone in bonesDiceScripts)
        {
            if (bone.IsRest == false)
            {
                return false;
            }
        }

        return true;
    }

    public void RemoveAllDice()
    {
        foreach (var dice in bonesGameObjects)
        {
            if (dice != null)
                Destroy(dice);
        }
        bonesGameObjects.Clear();
        bonesDiceScripts.Clear();
    }

    public void CreateCubes()
    {

        pointsLine = "";
        points = 0;
        RemoveAllDice();
        StartCoroutine(DelayBeforeCheck());
        for (var i = 0; i < countOfBones; i++)
        {
            var randomX = UnityEngine.Random.Range(-2f, 2f);
            var randomZ = UnityEngine.Random.Range(-2f, 2f);
            var position = new Vector3(centerBones.transform.position.x + randomX,
                centerBones.transform.position.y,
                centerBones.transform.position.z + randomZ);

            var randomEuler = new Vector3(
                UnityEngine.Random.Range(0, 360),
                UnityEngine.Random.Range(0, 360),
                UnityEngine.Random.Range(0, 360)
            );
            var cube = Instantiate(dice, position, Quaternion.Euler(randomEuler));
            var rb = cube.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.AddForce(UnityEngine.Random.insideUnitSphere * 5f, ForceMode.Impulse);
            }
            var d6 = cube.AddComponent<DiceScript>();
            bonesDiceScripts.Add(d6);
            bonesGameObjects.Add(cube);
        }
    }

    private void FixedUpdate()
    {
        if (checkDelayPassed && AllDiceStopped())
        {
            CalculateResults();
            checkDelayPassed = false;
        }
    }
}