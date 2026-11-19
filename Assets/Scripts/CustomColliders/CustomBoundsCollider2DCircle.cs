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
    }

    protected override void Awake()
    {
        base.Awake();
        radius = aabb.extents.x;
        faceNormals = new[] { Vector2.up };
    }

    public override float[] ProjectPointsOntoSeparatingAxis(Vector2 separatingAxis)
    {
        Vector2 middle = new Vector2(gameObject.transform.position.x, gameObject.transform.position.y);
        float projectedValue = Vector2.Dot(middle, separatingAxis);
        Debug.Log($"middle: {middle}, projectedValue: {projectedValue}");
        float projectedValueRadiusPositive = projectedValue + radius;
        float projectedValueRadiusNegative = projectedValue - radius;
        float[] values = { projectedValueRadiusNegative, projectedValueRadiusPositive };
        Array.Sort(values);
        return values;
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
    