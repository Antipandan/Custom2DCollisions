using CustomUtility;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class RefreshSlider : CustomMonobehaviour
{
    [SerializeField] private Slider slider;
    [SerializeField] private BenchmarkDataPooler benchmarkPooler;
    [SerializeField] private TextMeshProUGUI numberText;
    protected override void Awake()
    {
        base.Awake();
        if (benchmarkPooler != null &&  slider != null)
        {
            slider.maxValue = BenchmarkDataPooler.maxUpdateFrequencyMS;
            slider.value = benchmarkPooler.UpdateIntervalMs;
            ConfigureNrText();
        }
    }

    protected override void CheckReferences()
    {
        base.CheckReferences();
        ReferenceValidator.CheckComponentForNull(ref slider, gameObject, nameof(slider));
        ReferenceValidator.CheckComponentForNull(ref benchmarkPooler, gameObject, nameof(benchmarkPooler));
        ReferenceValidator.CheckComponentForNull(ref numberText, gameObject, nameof(numberText));
    }

    private void ConfigureNrText()
    {
        if (numberText != null)
        {
            numberText.text = $"{slider.value}";
        }
    }

    protected override void SubscribeEvents()
    {
        base.SubscribeEvents();
        if (slider == null) return;
        slider.onValueChanged.AddListener(ChangeNrSpawned);
    }

    protected override void UnsubscribeEvents()
    {
        slider.onValueChanged.RemoveListener(ChangeNrSpawned);
    }

    private void ChangeNrSpawned(float newValue)
    {
        if (benchmarkPooler != null)
        {
            ConfigureNrText();
            benchmarkPooler.UpdateIntervalMs = newValue;
        }
    }
    
}