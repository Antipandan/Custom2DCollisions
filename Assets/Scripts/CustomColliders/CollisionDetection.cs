using System;
using System.Collections.Generic;
using CollisionBenchmark;
using CustomUtility;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using Vectors;

public class CollisionDetection : Singleton<CollisionDetection>
{
    [SerializeField] private IntersectionCollisionStrategy collisionStrategy;
    private readonly List<CollisionPairs> allCollisionPairs = new List<CollisionPairs>();
    private readonly List<CustomBoundsCollider2D> collidersInScene = new List<CustomBoundsCollider2D>();
    private readonly HashSet<CustomBoundsCollider2D> collidersInSceneLUT = new HashSet<CustomBoundsCollider2D>();
    private EventBinding<CustomBoundsCollider2D> onNewColliderMade;
    private EventBinding<ResetBenchmark> onBenchmarkEnded;
    

    public IntersectionCollisionStrategy CollisionStrategy
    {
        get => collisionStrategy;
        set => collisionStrategy = value;
    }
    
    protected override void Awake()
    {
        base.Awake();
        SetupCollections();
        CheckReferences();
        onNewColliderMade = new EventBinding<CustomBoundsCollider2D>(PublishOnNewColliderMade);
        onBenchmarkEnded = new EventBinding<ResetBenchmark>(ResetCollections);
    }

    private void OnEnable()
    {
        SubscribeEvents();
    }

    private void OnDisable()
    {
        UnsubscribeEvents();
    }

    private void Update()
    {
        CheckCollision();
    }

    private void SetupCollections()
    {
        CustomBoundsCollider2D[] collidersInScene = FindObjectsByType<CustomBoundsCollider2D>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        this.collidersInScene.AddRange(collidersInScene);
        this.collidersInSceneLUT.AddRange(collidersInScene);
    }
    
    private void CheckReferences()
    {
        AddElementCollection(FindObjectsByType<CustomBoundsCollider2D>(FindObjectsInactive.Exclude, FindObjectsSortMode.None));
        allCollisionPairs.AddRange(CalculateAllCollisionPairs());
    }

    private void ResetCollections()
    {
        Debug.Log($"reseting!");
        ClearCollections();
        SetupCollections();
        allCollisionPairs.TrimExcess();
        collidersInScene.TrimExcess();
        collidersInSceneLUT.TrimExcess();
        allCollisionPairs.AddRange(CalculateAllCollisionPairs());
        Debug.Log($"colliders in scene: {collidersInScene.Count}");
        Debug.Log($"count: {allCollisionPairs.Count}");
    }

    private CollisionPairs[] CalculateAllCollisionPairs()
    {
        if (collidersInScene.Count <= 1)
        {
            Debug.Log($"returning null");
            return null;
        }
        int length = allCollisionPairs.Count;
        int reservedSize = Factorial(length) / (Factorial(length - 2) * Factorial(2));
        CollisionPairs[] result = new CollisionPairs[reservedSize];
        for (int i = 0; i < collidersInScene.Count; i++)
        {
            for (int j = i + 1; j < collidersInScene.Count; j++)
            {
                CustomBoundsCollider2D collider1 = collidersInScene[i];
                CustomBoundsCollider2D collider2 = collidersInScene[j];
                if (collider1 != collider2)
                {
                    allCollisionPairs.Add(new CollisionPairs(collider1, collider2));
                }
            }
        }
        return result;

        static int Factorial(int n)
        {
            int result = 1;
            for (int i = n; i >= 1; i--)
            {
                result *= i;
            }
            return result;
        }
    }

    private void SubscribeEvents()
    {
        UnsubscribeEvents();
        EventBus<CustomBoundsCollider2D>.Register(onNewColliderMade);
        EventBus<ResetBenchmark>.Register(onBenchmarkEnded);
        SceneManager.sceneUnloaded += Cleanup;
    }

    private void UnsubscribeEvents()
    {
        EventBus<CustomBoundsCollider2D>.DeRegister(onNewColliderMade);
        EventBus<ResetBenchmark>.DeRegister(onBenchmarkEnded);
        SceneManager.sceneUnloaded -= Cleanup;
    }

    private void Cleanup(Scene scene)
    {
        ClearCollections();
    }

    private void ClearCollections()
    {
        collidersInScene.Clear();
        collidersInSceneLUT.Clear();
        allCollisionPairs.Clear();
    }

    private bool AddElementCollection(CustomBoundsCollider2D newCollider)
    {
        // ReSharper disable once InvertIf
        if (collidersInSceneLUT.Add(newCollider))
        {
            collidersInScene.Add(newCollider);
            return true;
        }
        return false;
    }

    private void AddElementCollection(CustomBoundsCollider2D[] newColliders)
    {
        for (int i = 0; i < newColliders.Length; i++)
        {
            AddElementCollection(newColliders[i]);
        }
    }

    private void RecalculateCollisionPairs(CustomBoundsCollider2D newCollider)
    {
        int length = collidersInScene.Count - 1;
        List<CollisionPairs> newPairs = new List<CollisionPairs>(length);
        for (int i = 0; i < collidersInScene.Count; i++)
        {
            CustomBoundsCollider2D collider = collidersInScene[i];
            if (newCollider != collider) newPairs.Add(new CollisionPairs(newCollider, collider));
        }
        allCollisionPairs.AddRange(newPairs);
    }

    public void CheckCollision()
    {
        if (collisionStrategy == null) Logging.LogNullReferenceError(nameof(collisionStrategy), parentObject: gameObject);
        int length = allCollisionPairs.Count;
        for (int i = 0; i < length; i++)
        {
            CollisionPairs currentPair = allCollisionPairs[i];
            if (collisionStrategy.CheckCollisionBroad(currentPair))
            {
                collisionStrategy.DetectCollisionNarrow(currentPair);
            }
        }
    }

    public void PublishOnNewColliderMade(CustomBoundsCollider2D newCollider)
    {
        if (AddElementCollection(newCollider))
        {
            RecalculateCollisionPairs(newCollider);
        }
    }
}