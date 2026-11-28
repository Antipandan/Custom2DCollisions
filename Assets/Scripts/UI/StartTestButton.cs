using System.Collections.Generic;
using CollisionBenchmark;
using CustomUtility;
using CustomUtility.Singleton;
using UnityEngine;
using UnityEngine.UIElements;
using Button = UnityEngine.UI.Button;

public class StartTestButton : CustomSingleton<StartTestButton>
{
    [SerializeField] private Button startButton;
    public static readonly List<CustomBoundsCollider2D> instantiatedColliders = new List<CustomBoundsCollider2D>(5000);
    
    protected override void CheckReferences()
    {
        ReferenceValidator.CheckComponentForNull(ref startButton, gameObject, nameof(startButton));   
    }

    private void OnStartClicked()
    {
        EventBus<BenchmarkStarted>.Raise();
    }

    protected override void SubscribeEvents()
    {
        base.SubscribeEvents();
        if (startButton == null) return;
        startButton.onClick.AddListener(OnStartClicked);
    }

    protected override void UnsubscribeEvents()
    {
        if (startButton == null) return;
        startButton.onClick.RemoveListener(OnStartClicked);
    }
}