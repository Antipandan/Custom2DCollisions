using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObjects/GJK Pair Bounds", fileName = "GJK Pair Bounds")]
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
        PerformGJK(pair);
    }

    public override string CollisionStrategyName()
    {
        return "GJK Pair Bounds";
    }
}