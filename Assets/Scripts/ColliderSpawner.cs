using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using CustomUtility;
using UnityEngine;
using Random = System.Random;

public class ColliderSpawner : Singleton<ColliderSpawner>
{
    [SerializeField] private CircleCollider2D spawnArea;
    [SerializeField] [Range(0f, 60000f)]
    [Tooltip("Delay in milliseconds (ms)")] private float spawnDelay = 100f;
    [SerializeField] [Range(0, ushort.MaxValue)] private ushort nrSpawned = 1; 
    [SerializeField] private CustomBoundsCollider2D[] collidersToSpawn;
    [SerializeField] private int stateNumber = 0;
    private Random rand;

    public float SpawnDelay
    {
        get => spawnDelay;
    }

    public float SpawnDelaySeconds
    {
        get => spawnDelay / 1000f;
    }

    protected override void Awake()
    {
        CheckReferences();
        base.Awake();
        rand = new Random(stateNumber);
    }

    public void ChangeStateNumber(string newStateNumber)
    {
        Debug.Log($"newStateNumber: {newStateNumber}");
        int intState = 0;
        if (!int.TryParse(newStateNumber, out intState))
        {
            intState = CountChars(newStateNumber);
        }
        rand = new Random(intState);
        return;

        static int CountChars(string str)
        {
            int num = 0;
            foreach (char c in str)
            {
                num += c;
            }
            return num;
        }
    }

    private void OnEnable()
    {
        StartCoroutine(SpawnColliders());
    }

    private void OnDisable()
    {
        StopCoroutine(SpawnColliders());
    }

    private Vector2 ChooseSpawnArea(Random random)
    {
        Vector2 randomSpawnPlace = Vector2.zero;
        if (spawnArea) return randomSpawnPlace;
        Vector2 origin = spawnArea.transform.position;
        float radius = spawnArea.radius;

        float minX = origin.x - radius; float maxX = origin.x + radius;
        float minY = origin.y - radius; float maxY = origin.y + radius;
        
        float randomXPos = random.RangeFloat(minX, maxX);
        float randomYPos = random.RangeFloat(minY, maxY);
        return new Vector2(randomXPos, randomYPos);
    }

    private static CustomBoundsCollider2D SelectRandomCollider(ref CustomBoundsCollider2D[] collidersToSpawn,
        Random random)
    {
        int length = collidersToSpawn.Length;
        int randomIndex = random.Next(length);
        CustomBoundsCollider2D collider = collidersToSpawn[randomIndex];
        return collider;
    }

    private void CheckReferences()
    {
        ReferenceValidator.CheckObjectForNull(ref collidersToSpawn, gameObject, nameof(collidersToSpawn));
        ReferenceValidator.CheckObjectForNull(ref rand, out bool randNull, gameObject, nameof(rand), preventPlay: false);
        if (randNull) rand = new Random(stateNumber);
        ReferenceValidator.CheckComponentForNull(ref spawnArea, gameObject, nameof(spawnArea));
    }

    private IEnumerator SpawnColliders()
    {
        yield return new WaitForSeconds(SpawnDelaySeconds);
        for (int _ = 0; _ < nrSpawned; _++)
        {
            Vector2 spawnPosition = ChooseSpawnArea(rand);
            EventBus<CustomBoundsCollider2D>.Raise();
        }
    }
}