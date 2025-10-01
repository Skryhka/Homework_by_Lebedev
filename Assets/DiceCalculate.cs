using System;
using UnityEngine;

public class DiceScript : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;
    public int CurentSide { get; private set; }
    public bool IsRest { get; private set; }
    private bool isRest = false;
    [SerializeField] private float speedThreshold = 0.1f;

    private void Start()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody>();
    }

    private int GetUpwardSide()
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

        int[] values = new int[] { 5, 2, 4, 3, 1, 6 };

        var maxDot = -1f;
        var bestSide = 1;

        for (var i = 0; i < directions.Length; i++)
        {
            var dot = Vector3.Dot(directions[i], Vector3.up);
            if (dot > maxDot)
            {
                maxDot = dot;
                bestSide = values[i];
            }
        }

        return bestSide;
    }
    private void Update()
    {
        if (!isRest && IsBodyAtRest(rb))
        {
            CurentSide = GetUpwardSide();
            IsRest = true;
        }
    }
    private bool IsBodyAtRest(Rigidbody rb)
    {
        return rb.linearVelocity.magnitude < speedThreshold;
    }
}
