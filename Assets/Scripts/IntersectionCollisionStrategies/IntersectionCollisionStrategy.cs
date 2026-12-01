using System.Collections.Generic;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using UnityEngine;
using CollisionDetectionAlgorithm;
[System.Serializable]
public abstract class IntersectionCollisionStrategy : ScriptableObject
{
    public virtual bool SkipBroad
    {
        get => false;
    }

    public virtual bool SkipNarrow
    {
        get => false;
    }

    protected void PerformSAT(CollisionPairs colliders)
    {
        SeperatingAxisTheorem.CheckSeparatingAxisTheorem(colliders);
    }

    protected void PerformSAT(CollisionPairs[] colliders)
    {
        for (int i = 0; i < colliders.Length; i++)
        {
            SeperatingAxisTheorem.CheckSeparatingAxisTheorem(colliders[i]);
        }
    }

    protected void PerformGJK(CollisionPairs[] colliders)
    {
        for (int i = 0; i < colliders.Length; i++)
        {
            CollisionPairs pair = colliders[i];
            PerformGJK(pair);
        }
    }

    protected void PerformGJK(CollisionPairs colliders)
    {
        bool result = GillbertJohnsonKeerthi.CheckGillbertJohnsonKeerthi(colliders, out Simplex triangle);
        if (result)
        {
            Debug.Log($"enclosing triangle: {triangle.Points[0]}, {triangle.Points[1]}, {triangle.Points[2]}");
            ExpandingPolytopeAlgorithm.EPA(triangle, colliders);
        }
    }
    
    public virtual void DetectCollisionNarrow([CanBeNull] CollisionPairs[] colliders)
    {
        if (SkipNarrow || colliders == null || colliders.Length <= 1) return;
    }

    public virtual void DetectCollisionNarrow(CollisionPairs pair)
    {
        if (pair.Collider1 == null || pair.Collider2 == null) return;
    }

    public virtual bool CheckCollisionBroad(CustomBoundsCollider2D collider1, CustomBoundsCollider2D collider2)
    {
        if (SkipBroad) return true;
        bool earlyCheck = collider1 != collider2;
        bool intersectCheck = collider1.SpriteMover.SpriteRenderer.bounds.Intersects(collider2.SpriteMover.SpriteRenderer.bounds);
        return earlyCheck && intersectCheck;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public virtual bool CheckCollisionBroad(CollisionPairs colliders)
    {
        return CheckCollisionBroad(colliders.Collider1, colliders.Collider2);
    }

    public virtual string CollisionStrategyName()
    {
        return GetType().Name;
    }
}