using System;
using System.Collections;
using System.Globalization;
using System.Runtime.CompilerServices;
using CollisionBenchmark;
using CustomUtility;
using TMPro;
using UnityEngine;

public sealed class FPS : CustomMonobehaviour
{
    [SerializeField] private TextMeshProUGUI FPSCounter;
    [SerializeField] [Range(0f, 60000f)] private float updateIntervalMs = 250f;
    private int framesOver = 0;
    private bool sampleFPS = false;
    private EventBinding<BenchmarkStarted> start;
    private EventBinding<BenchmarkEnded> stop;
    public float UpdateIntervalMs
    {
        get => updateIntervalMs;
    }

    public float UpdateIntervalSeconds
    {
        get => updateIntervalMs / 1000f;
    }

    public float CurrentFPS
    {
        get => 1 / Time.unscaledDeltaTime;
    }

    protected override void Awake()
    {
        base.Awake();
        start = new EventBinding<BenchmarkStarted>(OnBenchmarkStarted);
        stop = new EventBinding<BenchmarkEnded>(OnBenchmarkEnded);
    }

    protected override void OnEnable()
    {
        SubscribeEvents();
        StartCoroutine(UpdateFPS());
    }

    protected override void OnDisable()
    {
        UnsubscribeEvents();
        StopCoroutine(UpdateFPS());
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

    protected override void CheckReferences()
    {
        ReferenceValidator.CheckComponentForNull(ref FPSCounter, gameObject, nameof(FPSCounter));    
    }

    private void OnBenchmarkStarted()
    {
        sampleFPS = true;
        framesOver = 0;
    }

    private void OnBenchmarkEnded()
    {
        sampleFPS = false;
    }

    private void Update()
    {
        if (CurrentFPS < Constants.lowestFPS) framesOver++;
        else framesOver = 0;
    }

    private IEnumerator UpdateFPS()
    {
        while (true)
        {
            if (framesOver >= Constants.underLowestCountFrames)
            {
                Debug.Log($"Test automatically aborted due to low framerates!");
                EventBus<BenchmarkEnded>.Raise();
            }
            HandleUpdateText();
            if (sampleFPS) SamplePerformance();
            yield return new WaitForSeconds(UpdateIntervalSeconds);
        }

        yield break;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        void HandleUpdateText()
        {
            float FPS = 1 / Time.unscaledDeltaTime;
            if (FPSCounter != null)
            {
                FPSCounter.text = $"FPS: {FPS.ToString("0.00", CultureInfo.CurrentCulture)}";
            }
        }
    }

    private void SamplePerformance()
    {
        BenchmarkData data = new BenchmarkData(CurrentFPS, ColliderCount.Instance.NrColliders);
        EventBus<BenchmarkData>.Raise(data);
    }
}