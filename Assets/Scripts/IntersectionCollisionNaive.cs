using System;
using DefaultNamespace;

[Serializable]
public class IntersectionCollisionNaive : IntersectionCollisionStrategy
{
    public override void DetectCollisions(CollisionPairs[] colliders)
    {
        base.DetectCollisions(colliders);
        for (int i = 0; i < colliders.Length; i++)
        {
            
        }
    }
}