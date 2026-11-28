using CollisionBenchmark;
using CustomUtility;
using CustomUtility.Singleton;
using UnityEngine;
using Button = UnityEngine.UI.Button;
public class StopTestButton : CustomSingleton<StopTestButton>
{
    [SerializeField] private Button endButton;

    protected override void CheckReferences()
    {
        base.CheckReferences();
        ReferenceValidator.CheckComponentForNull(ref endButton, gameObject, nameof(endButton));
    }

    private static void OnEndClicked()
    {
        EventBus<BenchmarkEnded>.Raise();
    }

    protected override void SubscribeEvents()
    {
        base.SubscribeEvents();
        if (endButton == null) return;
        endButton.onClick.AddListener(OnEndClicked);
    }

    protected override void UnsubscribeEvents()
    {
        if (endButton == null) return;
        endButton.onClick.RemoveListener(OnEndClicked);
    }
}