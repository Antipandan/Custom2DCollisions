using System.Collections.Generic;
using DefaultNamespace;

public abstract class IntersectionCollisionStrategy
{
    public virtual void DetectCollisions(CollisionPairs[] colliders)
    {
        if (colliders.Length <= 1) return;
    }
}