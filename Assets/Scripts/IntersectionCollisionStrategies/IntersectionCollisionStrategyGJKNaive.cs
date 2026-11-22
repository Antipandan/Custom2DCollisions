using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObjects/Intersection Collision Strategy Naive GJK", fileName = "Intersection Collision Strategy Naive GJK")]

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
}