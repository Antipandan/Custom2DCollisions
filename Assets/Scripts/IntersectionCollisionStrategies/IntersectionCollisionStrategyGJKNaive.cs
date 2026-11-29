using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObjects/GJK Naive", fileName = "GJK Naive")]

public class IntersectionCollisionStrategyGJKNaive : IntersectionCollisionStrategy
{
    public override bool CheckCollisionBroad(CollisionPairs pair)
    {
        return true;
    }

    public override void DetectCollisionNarrow(CollisionPairs pair)
    {
        base.DetectCollisionNarrow(pair);
        PerformGJK(pair);
    }

    public override string CollisionStrategyName()
    {
        return "GJK Naive";
    }
}