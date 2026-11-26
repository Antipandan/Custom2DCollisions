using System;
using System.Collections.Generic;
using CustomUtility;
using UnityEngine;

public class CustomBoundsCollider2DRectangle : CustomBoundsCollider2D, IPoints
{
    
    public Transform Transform { get => transform; }
    
    protected override void Awake()
    {
        faceNormals = new[] { Vector2.up, Vector2.down, Vector2.left, Vector2.right };
        base.Awake();
        Debug.Log($"rectangle bounds: {OBBExtents}");
    }

    public override float[] ProjectPointsOntoSeparatingAxis(Vector2 separatingAxis)
    {
        if (RotatedFaceNormals == null) return null;
        Vector2 middle = gameObject.transform.position;
        Matrix2x2 rotationMatrix = Matrix2x2.ConstructRotationMatrix(gameObject.transform.localEulerAngles.z * Mathf.Deg2Rad);
        Vector2[] Vertices = GetAllConvexPoints(gameObject.transform.position);
        Vector2 bottomLeftRotated = Vertices[0];
        Vector2 topLeftRotated = Vertices[1];
        Vector2 topRightRotated = Vertices[2];
        Vector2 bottomRightRotated = Vertices[3];
        float point1 = Vector2.Dot(bottomLeftRotated, separatingAxis);
        float point2 = Vector2.Dot(topLeftRotated, separatingAxis);
        float point3 = Vector2.Dot(topRightRotated, separatingAxis);
        float point4 = Vector2.Dot(bottomRightRotated, separatingAxis);
        float[] results = {point1, point2, point3, point4};
        Array.Sort(results);
        return results;
    }

    public override void ProjectPointsOntoSeparatingAxis(Vector2 separatingAxis, out float min, out float max)
    {
        min = 0; max = 0;
        float[] values = ProjectPointsOntoSeparatingAxis(separatingAxis);
        min = values[0];
        max = values[^1];
    }

    public override Vector2 GetSupportPoint(Vector2 direction, Vector2 center = default)
    {
        Vector2[] vertices = GetAllConvexPoints(center);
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

    public Vector2[] GetAllConvexPoints(Vector2 center = default)
    {
        Vector2 gameObjectCenter = gameObject.transform.position;
        Matrix2x2 rotationMatrix = Matrix2x2.ConstructRotationMatrixDegrees(gameObject.transform.localEulerAngles.z);
        Vector2 pivotBottomLeft = (new Vector2(-OBBExtents.x, -OBBExtents.y) +
                                   gameObjectCenter);
        Vector2 pivotTopLeft = (new Vector2(-OBBExtents.x, OBBExtents.y) +
                                gameObjectCenter);
        Vector2 pivotTopRight = (new Vector2(OBBExtents.x, OBBExtents.y) +
                                 gameObjectCenter);
        Vector2 pivotBottomRight = (new Vector2(OBBExtents.x, -OBBExtents.y) +
                                    gameObjectCenter);
        
        Vector2 bottomLeft = ((pivotBottomLeft - center) *  rotationMatrix) + center;
        Vector2 topLeft = ((pivotTopLeft - center) *  rotationMatrix) + center;
        Vector2 topRight = ((pivotTopRight - center) *  rotationMatrix) + center;
        Vector2 bottomRight = ((pivotBottomRight - center) *  rotationMatrix) + center;
        return new []{bottomLeft, topLeft, topRight, bottomRight};
    }
}