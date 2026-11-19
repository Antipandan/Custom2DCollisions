using System;
using UnityEngine;

public class CustomBoundsCollider2DRectangle : CustomBoundsCollider2D
{
    private Vector2 extends;
    
    protected override void Awake()
    {
        faceNormals = new[] { Vector2.up, Vector2.down, Vector2.left, Vector2.right };
        base.Awake();
        extends = aabb.extents;
    }

    public override float[] ProjectPointsOntoSeparatingAxis(Vector2 separatingAxis)
    {
        Debug.Log($"from: {gameObject.name}");
        if (RotatedFaceNormals == null) return null;
        Vector3 middle = gameObject.transform.position;
        Debug.Log($"middle: {middle}");
        float point1 = Vector2.Dot(new Vector2(middle.x - extends.x, middle.y - extends.y), separatingAxis);
        float point2 = Vector2.Dot(new Vector2(middle.x - extends.x, middle.y + extends.y), separatingAxis);
        float point3 = Vector2.Dot(new Vector2(middle.x + extends.x, middle.y + extends.y), separatingAxis);
        float point4 = Vector2.Dot(new Vector2(middle.x + extends.x, middle.y - extends.y), separatingAxis);
        float[] results = new []{point1, point2, point3, point4};
        Array.Sort(results);
        return results;
    }
}