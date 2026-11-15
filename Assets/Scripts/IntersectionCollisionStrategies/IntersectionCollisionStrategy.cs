using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DefaultNamespace;
using UnityEngine;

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
    
    public virtual void DetectCollisionNarrow(CollisionPairs[] colliders)
    {
        if (SkipNarrow || colliders.Length <= 1) return;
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
}