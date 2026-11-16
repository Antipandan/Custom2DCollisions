using System;
using DefaultNamespace;
using UnityEngine;

public class CustomBoundsCollider2DRectangle : CustomBoundsCollider2D
{

    protected override void Awake()
    {
        faceNormals = new[] { Vector2.up, Vector2.down, Vector2.left, Vector2.right };
        base.Awake();
    }
    protected override void CheckCollisionBounds()
    {
        Vector2 minPosition = boundsCollider.GetMinPosition;
        Vector2 maxPosition = boundsCollider.GetMaxPosition;
        Bounds shapeBounds = spriteMover.SpriteRenderer.bounds;
        if (gameObject.transform.position.x + shapeBounds.extents.x >= maxPosition.x)
        {
            FlipXMovement();
        }
        else if (gameObject.transform.position.x - shapeBounds.extents.x <= minPosition.x)
        {
            FlipXMovement();
        }

        if (gameObject.transform.position.y + shapeBounds.extents.y >= maxPosition.y)
        {
            FlipYMovement();
        }
        
        else if (gameObject.transform.position.y - shapeBounds.extents.y <= minPosition.y)
        {
            FlipYMovement();
        }
    }

    public override float[] ProjectPointsOntoSeperatingAxis(Vector2 seperatingAxis)
    {
        if (RotatedFaceNormals == null) return null;
        float point1 = Vector2.Dot(RotatedFaceNormals[0], seperatingAxis);
        float point2 = Vector2.Dot(RotatedFaceNormals[1], seperatingAxis);
        float point3 = Vector2.Dot(RotatedFaceNormals[2], seperatingAxis);
        float point4 = Vector2.Dot(RotatedFaceNormals[3], seperatingAxis);
        float[] results = new []{point1, point2, point3, point4};
        Array.Sort(results);
        return results;
    }
}