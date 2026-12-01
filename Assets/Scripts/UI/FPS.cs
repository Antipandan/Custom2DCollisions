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

    public static float CurrentFPS
    {
        get => 1 / Time.unscaledDeltaTime;
    }

    protected override void Awake()
    {
        base.Awake();
        QualitySettings.vSyncCount = 0;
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
            if (framesOver >= Constants.underLowestCountFrames)
            {
                Debug.Log($"Test automatically aborted due to low framerates!");
                Benchmark.StopBenchmark();
            }
            HandleUpdateText();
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


}