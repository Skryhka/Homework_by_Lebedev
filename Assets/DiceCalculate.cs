using System;
using UnityEngine;

public class DiceScript : MonoBehaviour
{
    public int CurentSide { get; private set; }

    public int GetUpwardSide()
    {
        Vector3[] directions = new Vector3[]
        {
            transform.up,        // 1
            -transform.up,       // 6  
            transform.right,     // 5
            -transform.right,    // 2
            transform.forward,   // 4
            -transform.forward   // 3
        };

        int[] values = new int[] { 1, 6, 5, 2, 4, 3 };

        float maxDot = -1f;
        int bestSide = 1;

        for (int i = 0; i < directions.Length; i++)
        {
            float dot = Vector3.Dot(directions[i], Vector3.up);
            if (dot > maxDot)
            {
                maxDot = dot;
                bestSide = values[i];
            }
        }

        return bestSide;
    }
}