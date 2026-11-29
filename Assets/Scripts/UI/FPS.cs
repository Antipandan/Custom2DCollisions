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

    protected override void OnEnable()
    {
        StartCoroutine(UpdateFPS());
    }

    protected override void OnDisable()
    {
        StopCoroutine(UpdateFPS());
    }

    protected override void CheckReferences()
    {
        ReferenceValidator.CheckComponentForNull(ref FPSCounter, gameObject, nameof(FPSCounter));    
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
            if (framesOver >= Constants.underLowestCountFrames) EventBus<BenchmarkEnded>.Raise();
            HandleUpdateText();
            SamplePerformance();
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