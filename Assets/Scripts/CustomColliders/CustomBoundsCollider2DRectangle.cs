using System;
using UnityEngine;

public class CustomBoundsCollider2DRectangle : CustomBoundsCollider2D
{
    private Vector2 extends;
    
    protected override void Awake()
    {
        faceNormals = new[] { Vector2.up, Vector2.down, Vector2.left, Vector2.right };
        base.Awake();
        extends = spriteMover.SpriteBounds.extents;
    }

    protected override void OnDrawGizmos()
    {
        base.OnDrawGizmos();
        Vector3 constSize = Vector3.one * 1 / 100f;
        Gizmos.color = Color.red;
        Bounds currentBounds = spriteMover.SpriteBounds;
        
        Gizmos.DrawCube(currentBounds.center, constSize);
        Gizmos.DrawCube(currentBounds.center + new Vector3(-currentBounds.extents.x, 0f),  constSize);
        Gizmos.DrawCube(currentBounds.center + new Vector3(+currentBounds.extents.x, 0f),  constSize);
        Gizmos.DrawCube(currentBounds.center + new Vector3(0f, currentBounds.extents.y),  constSize);
        Gizmos.DrawCube(currentBounds.center + new Vector3(0f, -currentBounds.extents.y),  constSize);
    }

    public override float[] ProjectPointsOntoSeparatingAxis(Vector2 separatingAxis)
    {
        if (RotatedFaceNormals == null) return null;
        Vector3 middle = gameObject.transform.position;
        float point1 = Vector2.Dot(new Vector2(middle.x - extends.x, middle.y - extends.y), separatingAxis);
        float point2 = Vector2.Dot(new Vector2(middle.x - extends.x, middle.y + extends.y), separatingAxis);
        float point3 = Vector2.Dot(new Vector2(middle.x + extends.x, middle.y + extends.y), separatingAxis);
        float point4 = Vector2.Dot(new Vector2(middle.x + extends.x, middle.y - extends.y), separatingAxis);
        float[] results = new []{point1, point2, point3, point4};
        Array.Sort(results);
        return results;
    }
}