using System;
using System.Collections.Generic;
using CustomUtility;
using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine;
using Random = Unity.Mathematics.Random;

public sealed class CustomBoundsCollider2DCircle : CustomBoundsCollider2D, IRandomizable
{
    private float radius = 0f;
    public float Radius
    {
        get => radius;
        private set => radius = value;
    }

    protected override void Awake()
    {
        base.Awake();
        radius = OBBExtents.x;
        faceNormals = new[] { Vector2.up };
    }

    public override float[] ProjectPointsOntoSeparatingAxis(Vector2 separatingAxis)
    {
        Vector2 middle = new Vector2(gameObject.transform.position.x, gameObject.transform.position.y);
        float projectedValue = Vector2.Dot(middle, separatingAxis);
        float projectedValueRadiusPositive = projectedValue + radius;
        float projectedValueRadiusNegative = projectedValue - radius;
        float[] values = { projectedValueRadiusNegative, projectedValueRadiusPositive };
        Array.Sort(values);
        return values;
    }

    public override void ProjectPointsOntoSeparatingAxis(Vector2 separatingAxis, out float min, out float max)
    {
        Vector2 middle = new Vector2(gameObject.transform.position.x, gameObject.transform.position.y);
        float projectedValue = Vector2.Dot(separatingAxis, middle);
        min = projectedValue - radius;
        max = projectedValue + radius;
    }
    
    public override Vector2 GetSupportPoint(Vector2 direction, Vector2 center = default)
    {
        Vector2 supportPoint = (Vector2)gameObject.transform.position + (radius * direction.normalized);
        return supportPoint;
    }

    public static CustomBoundsCollider2DCircle CreateCircleCollider2D(Vector2 spawnPosition, float radius,
        [CanBeNull] SpriteMover mover)
    {
        CustomBoundsCollider2DCircle collider = Instantiate(new GameObject()).AddComponent<CustomBoundsCollider2DCircle>();
        collider.radius = radius;
        collider.transform.position = spawnPosition;
        SpriteMover localMover = collider.AddComponent<SpriteMover>();
        if (mover != null) mover.CopyComponent(localMover);
        return collider;
    }
}
    