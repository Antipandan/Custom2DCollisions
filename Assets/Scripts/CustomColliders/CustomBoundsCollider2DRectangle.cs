using System;
using System.Collections.Generic;
using CustomUtility;
using UnityEngine;

public class CustomBoundsCollider2DRectangle : CustomBoundsCollider2D, IPoints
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
        Vector2 middle = gameObject.transform.position;
        Matrix2x2 rotationMatrix = Matrix2x2.ConstructRotationMatrix(gameObject.transform.localEulerAngles.z * Mathf.Deg2Rad);
        Vector2 bottomLeftRotated = (Vector2)middle + (new Vector2(-extends.x, -extends.y) * rotationMatrix);
        Vector2 topLeftRotated = middle + (new Vector2(-extends.x, extends.y) * rotationMatrix);
        Vector2 topRightRotated = middle + (new Vector2(extends.x, extends.y) * rotationMatrix);
        Vector2 bottomRightRotated = middle + (new Vector2(extends.x, -extends.y) * rotationMatrix);
        float point1 = Vector2.Dot(bottomLeftRotated, separatingAxis);
        float point2 = Vector2.Dot(topLeftRotated, separatingAxis);
        float point3 = Vector2.Dot(topRightRotated, separatingAxis);
        float point4 = Vector2.Dot(bottomRightRotated, separatingAxis);
        float[] results = new []{point1, point2, point3, point4};
        Array.Sort(results);
        return results;
    }

    public override Vector2 GetSupportPoint(Vector2 direction)
    {
        Vector2[] vertices = GetAllConvexPoints();
        Vector2 supportPoint = vertices[0];
        Vector2 normalizedDirection = direction.normalized;
        for (int i = 0; i < vertices.Length; i++)
        {
            Vector2 vertex = vertices[i];
            if (Vector2.Dot(vertex, normalizedDirection) > Vector2.Dot(supportPoint, normalizedDirection))
            {
                supportPoint = vertex;
            }
        }

        return supportPoint;
    }

    public Vector2[] GetAllConvexPoints()
    {
        Bounds currentBounds = spriteMover.SpriteBounds;
        Matrix2x2 rotationMatrix =
            Matrix2x2.ConstructRotationMatrix(gameObject.transform.localEulerAngles.z * Mathf.Deg2Rad);
        Vector2 bottomLeft = ((new Vector2(-currentBounds.extents.x, -currentBounds.extents.y) + (Vector2)currentBounds.center)) * rotationMatrix;
        Vector2 topLeft = (new Vector2(-currentBounds.extents.x, currentBounds.extents.y)  + (Vector2)currentBounds.center) * rotationMatrix;
        Vector2 topRight = (new Vector2(currentBounds.extents.x, currentBounds.extents.y) + (Vector2)currentBounds.center) * rotationMatrix;
        Vector2 bottomRight = (new Vector2(currentBounds.extents.x, -currentBounds.extents.y) + (Vector2)currentBounds.center) * rotationMatrix;
        return new []{bottomLeft, topLeft, topRight, bottomRight};
    }
}