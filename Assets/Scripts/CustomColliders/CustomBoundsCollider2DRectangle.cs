using System;
using UnityEngine;

public class CustomBoundsCollider2DRectangle : CustomBoundsCollider2D
{
    protected override void Awake()
    {
        faceNormals = new[] { Vector2.up, Vector2.down, Vector2.left, Vector2.right };
        base.Awake();
    }

    public override float[] ProjectPointsOntoSeparatingAxis(Vector2 separatingAxis)
    {
        if (RotatedFaceNormals == null) return null;
        float point1 = Vector2.Dot(RotatedFaceNormals[0], separatingAxis);
        float point2 = Vector2.Dot(RotatedFaceNormals[1], separatingAxis);
        float point3 = Vector2.Dot(RotatedFaceNormals[2], separatingAxis);
        float point4 = Vector2.Dot(RotatedFaceNormals[3], separatingAxis);
        float[] results = new []{point1, point2, point3, point4};
        Array.Sort(results);
        return results;
    }
}