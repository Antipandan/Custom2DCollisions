using System.Collections;
using System.Collections.Generic;
using CollisionBenchmark;
using CustomUtility;
using CustomUtility.Events;
using UnityEngine;

public class BenchmarkDataPooler : CustomMonoBehaviour
{
    public const float maxUpdateFrequencyMS = 1000f;
    [SerializeField] [Range(0f, maxUpdateFrequencyMS)] private float updateIntervalMs = 50f;
    private List<BenchmarkData> benchmarkData;
    public float UpdateIntervalMs { get => updateIntervalMs; set => updateIntervalMs = Mathf.Clamp(value, 0, maxUpdateFrequencyMS); }
    public float UpdateIntervalSeconds { get => updateIntervalMs / 1000f; }
    private EventBinding<BenchmarkStarted> start;
    private EventBinding<BenchmarkEnded> stop;

    protected override void Awake()
    {
        base.Awake();
        start = new EventBinding<BenchmarkStarted>(OnBenchmarkStarted);
        stop = new EventBinding<BenchmarkEnded>(OnBenchmarkEnded);
    }

    private IEnumerator SamplePerformance()
    {
        while (true)
        {
            float currentFPS = FPS.CurrentFPS;
            BenchmarkData data = new BenchmarkData(currentFPS, ColliderCount.Instance.TotalNrColliders);
            EventBus<BenchmarkData>.Raise(data);
            yield return new WaitForSeconds(UpdateIntervalSeconds);
        }
        yield break;
    }

    private void OnBenchmarkStarted()
    {
        StartCoroutine(SamplePerformance());
    }

    private void OnBenchmarkEnded()
    {
        StopAllCoroutines();
    }
    protected override void SubscribeEvents()
    {
        base.SubscribeEvents();
        EventBus<BenchmarkStarted>.Register(start);
        EventBus<BenchmarkEnded>.Register(stop);
    }

    protected override void UnsubscribeEvents()
    {
        EventBus<BenchmarkStarted>.DeRegister(start);
        EventBus<BenchmarkEnded>.DeRegister(stop);
    }
}