using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObjects/Intersection Collision Strategy Bounds Pair GJK", fileName = "Intersection Collision Strategy Bounds Pair GJK")]
public class IntersectionCollisionStrategyPairBoundsGJK : IntersectionCollisionStrategy
{
    public override bool CheckCollisionBroad(CollisionPairs colliders)
    {
        return base.CheckCollisionBroad(colliders);
    }

    public override bool CheckCollisionBroad(CustomBoundsCollider2D collider1, CustomBoundsCollider2D collider2)
    {
        return base.CheckCollisionBroad(collider1, collider2);
    }

    public override void DetectCollisionNarrow(CollisionPairs pair)
    {
        base.DetectCollisionNarrow(pair);
    }
}