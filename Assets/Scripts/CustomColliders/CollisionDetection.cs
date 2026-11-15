using System.Collections.Generic;
using DefaultNamespace;
using UnityEngine;
using UnityEngine.Events;

public class CollisionDetection : Singleton<CollisionDetection>
{
    private readonly List<CollisionPairs> colliderPairs = new List<CollisionPairs>();
    private UnityEvent onCollisionDetected = new UnityEvent();

    public UnityEvent OnCollisionDetected
    {
        get => onCollisionDetected;
    }
    
    protected override void Awake()
    {
        base.Awake();
    }

    public void CheckCollision(CollisionPairs[] pairs)
    {
        int length = pairs.Length;
        for (int i = 0; i < length; i++)
        {
           SeperatingAxisTheorem.CheckSeperatingAxisTheorem(pairs[i]); 
        }
    }
}