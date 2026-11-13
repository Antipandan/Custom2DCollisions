using System;
using UnityEngine;

[Serializable]
[CreateAssetMenu(menuName = "ScriptableObjects/Intersection Collision Strategy Naive", fileName = "Intersection Collision Strategy")]
public sealed class IntersectionCollisionNaive : IntersectionCollisionStrategy
{
    public override void DetectCollisionNarrow(CollisionPairs[] colliders)
    {
        base.DetectCollisionNarrow(colliders);
        for (int i = 0; i < colliders.Length; i++)
        {
            continue;
        }
    }

    public override bool CheckCollisionBroad(CollisionPairs colliders)
    {
        return true;
    }
}