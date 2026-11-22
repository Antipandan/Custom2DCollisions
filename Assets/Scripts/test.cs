using System;
using UnityEngine;

public class test : MonoBehaviour
{
    [SerializeField] private Vector2 pointA;
    [SerializeField] private Vector2 pointB;

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(pointA, 0.2f);
        Gizmos.DrawSphere(pointB, 0.2f);
        Gizmos.color = Color.green;
        Gizmos.DrawLine(pointA, pointB);
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(pointA, Vector2.zero);
        Vector2 AB = pointA - pointB;
        Vector2 AO = -pointA;
        Gizmos.color = Color.blue;
        Vector2 tripleCross = Vector3.Cross(Vector3.Cross(AB, AO), AB);
        Gizmos.DrawLine(Vector2.zero, tripleCross);
    }
}