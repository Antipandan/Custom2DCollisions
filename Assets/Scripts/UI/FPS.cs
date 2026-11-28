using System;
using System.Collections;
using System.Globalization;
using System.Runtime.CompilerServices;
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

    private IEnumerator UpdateFPS()
    {
        while (true)
        {
            if (CurrentFPS < Constants.lowestFPS) framesOver++;
            else framesOver = 0;
            
            if (framesOver >= Constants.underLowestCountFrames)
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