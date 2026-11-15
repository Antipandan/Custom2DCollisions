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
        Debug.Log($"narrow, colliders lenght: {colliders.Length}");
        for (int i = 0; i < colliders.Length; i++)
        {
            SeperatingAxisTheorem.CheckSeperatingAxisTheorem(colliders[i]);
        }
    }

    public override bool CheckCollisionBroad(CollisionPairs colliders)
    {
        return true;
    }
}