using System.Runtime.CompilerServices;
using CollisionBenchmark;
using CustomUtility;
using CustomUtility.Singleton;
using TMPro;
using UnityEngine;

public class ColliderCount : CustomSingleton<ColliderCount>
{
    [SerializeField] private TextMeshProUGUI text;
    private int startingNrColliders;
    private int nrColliders;
    private EventBinding<CustomBoundsCollider2D> onNewColliderSpawned;
    private EventBinding<BenchmarkEnded> onBenchmarkEnded;
    
    public int NrColliders
    {
        get => nrColliders;
    }

    public int TotalNrColliders
    {
        get => nrColliders + startingNrColliders;
    }

    protected override void Awake()
    {
        base.Awake();
        startingNrColliders = findNrColliders();
        ConfigureText(startingNrColliders);
        onNewColliderSpawned = new EventBinding<CustomBoundsCollider2D>(IncrementColliderCount);
        onBenchmarkEnded = new EventBinding<BenchmarkEnded>(ResetCount);
    }

    protected override void SubscribeEvents()
    {
        UnsubscribeEvents();
        EventBus<CustomBoundsCollider2D>.Register(onNewColliderSpawned);
        EventBus<BenchmarkEnded>.Register(onBenchmarkEnded);
    }

    protected override void UnsubscribeEvents()
    {
        EventBus<CustomBoundsCollider2D>.DeRegister(onNewColliderSpawned);
        EventBus<BenchmarkEnded>.DeRegister(onBenchmarkEnded);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private int findNrColliders()
    {
        int amount = FindObjectsByType<CustomBoundsCollider2D>(FindObjectsInactive.Exclude, FindObjectsSortMode.None).Length;
        return amount;
    }

    private void ResetCount()
    {
        nrColliders = 0;
        ConfigureText(startingNrColliders);
    }

    private void ConfigureText(int amount = 0)
    {
        if (text == null) return;
        text.text = $"Colliders: {amount}";
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void IncrementColliderCount()
    {
        nrColliders++;
        ConfigureText(nrColliders);
    }

    protected override void CheckReferences()
    {
        ReferenceValidator.CheckComponentForNull(ref text, gameObject, nameof(text));
    }
    
}