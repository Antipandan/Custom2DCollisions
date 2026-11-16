using System;
using UnityEngine;

[Serializable]
[CreateAssetMenu(menuName = "ScriptableObjects/Intersection Collision Strategy Naive", fileName = "Intersection Collision Strategy")]
public sealed class IntersectionCollisionNaive : IntersectionCollisionStrategy
{
    public override bool SkipBroad
    {
        get => true;
    }

    public override void DetectCollisionNarrow(CollisionPairs[] colliders)
    {
        base.DetectCollisionNarrow(colliders);
        for (int i = 0; i < colliders!.Length; i++)
        {
            SeperatingAxisTheorem.CheckSeparatingAxisTheorem(colliders[i]);
        }
    }

    public override void DetectCollisionNarrow(CollisionPairs pair)
    {
        base.DetectCollisionNarrow(pair);
        SeperatingAxisTheorem.CheckSeparatingAxisTheorem(pair);
    }

    public override bool CheckCollisionBroad(CollisionPairs colliders)
    {
        return true;
    }
}