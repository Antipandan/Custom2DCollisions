using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using CollisionBenchmark;
using CustomUtility;
using CustomUtility.Events;
using UnityEngine;
using Random = System.Random;

public class ColliderSpawner : Singleton<ColliderSpawner>
{
    [SerializeField] private CircleCollider2D spawnArea;
    [SerializeField] [Range(0f, 60000f)]
    [Tooltip("Delay in milliseconds (ms)")] private float spawnDelay = 10f;
    [SerializeField] [Min(0)] private int nrSpawned = 7500; 
    [SerializeField] private GameObject[] collidersToSpawn;
    [SerializeField] private int stateNumber = 0;
    private EventBinding<BenchmarkStarted> benchmarkStarted;
    private EventBinding<BenchmarkEnded> benchmarkEnded;
    private List<CustomBoundsCollider2D> instantiatedColliders = new List<CustomBoundsCollider2D>(Constants.preAllocatedColliders);
    private Random rand;

    public float SpawnDelay
    {
        get => spawnDelay;
    }

    public float SpawnDelaySeconds
    {
        get => spawnDelay / 1000f;
    }

    public int NrSpawned
    {
        get => nrSpawned;
        set => nrSpawned = Math.Max(value, 0);
    }

    public int StateNumber
    {
        get => stateNumber;
    }

    protected override void Awake()
    {
        CheckReferences();
        base.Awake();
        rand = new Random(stateNumber);
        benchmarkEnded = new EventBinding<BenchmarkEnded>(StopSpawning);
        benchmarkStarted = new EventBinding<BenchmarkStarted>(StartSpawning);
    }

    private void StartSpawning()
    {
        StartCoroutine(SpawnColliders());
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void StopSpawning()
    {
        StopAllCoroutines();
        foreach (CustomBoundsCollider2D collider in instantiatedColliders)
        {
            collider.gameObject.SetActive(false);
            Destroy(collider.gameObject);
        }
        instantiatedColliders.Clear();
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
        SubscribeEvents();
    }

    private void SubscribeEvents()
    {
        UnSubscribeEvents();
        EventBus<BenchmarkStarted>.Register(benchmarkStarted);
        EventBus<BenchmarkEnded>.Register(benchmarkEnded);
    }

    private void UnSubscribeEvents()
    {
        EventBus<BenchmarkStarted>.DeRegister(benchmarkStarted);
        EventBus<BenchmarkEnded>.DeRegister(benchmarkEnded);
    }

    private void OnDisable()
    {
        UnSubscribeEvents();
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
        int toSpawn = nrSpawned;
        for (int _ = 0; _ < toSpawn; _++)
        {
            Vector2 spawnPosition = ChooseSpawnArea(rand);
            CustomBoundsCollider2D colliderType = collidersToSpawn[rand.Next(0, collidersToSpawn.Length)].GetComponent<CustomBoundsCollider2D>();
            CustomBoundsCollider2D newlyInstantiatedCollider = Instantiate(colliderType, spawnPosition, Quaternion.identity);
            EventBus<CustomBoundsCollider2D>.Raise(newlyInstantiatedCollider);
            newlyInstantiatedCollider.Randomize(rand);
            instantiatedColliders.Add(newlyInstantiatedCollider);
            yield return new WaitForSeconds(SpawnDelaySeconds);
        }
    }
}