using System;
using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObjects/SAT Pair Bounds", fileName = "SAT Pair Bounds")]
public class IntersectionCollisionStrategyBoundsPair : IntersectionCollisionStrategy
{
    public override void DetectCollisionNarrow(CollisionPairs[] colliders)
    {
        base.DetectCollisionNarrow(colliders);
    }

    public override void DetectCollisionNarrow(CollisionPairs pair)
    {
        base.DetectCollisionNarrow(pair);
        PerformSAT(pair);
    }

    public override bool CheckCollisionBroad(CustomBoundsCollider2D collider1, CustomBoundsCollider2D collider2)
    {
        return base.CheckCollisionBroad(collider1, collider2);
    }

    public override bool CheckCollisionBroad(CollisionPairs colliders)
    {
        return base.CheckCollisionBroad(colliders);
    }

    public override string CollisionStrategyName()
    {
        return "SAT Pair Bounds";
    }
}