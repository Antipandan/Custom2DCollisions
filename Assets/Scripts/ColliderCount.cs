using System.Runtime.CompilerServices;
using CustomUtility;
using TMPro;
using UnityEngine;

public class ColliderCount : CustomMonobehaviour
{
    [SerializeField] private TextMeshProUGUI text;
    private int nrColliders;
    private EventBinding<CustomBoundsCollider2D> onNewColliderSpawned;
    protected override void Awake()
    {
        base.Awake();
        findNrColliders();
        ConfigureText();
        onNewColliderSpawned = new EventBinding<CustomBoundsCollider2D>(IncrementColliderCount);
    }

    protected override void SubscribeEvents()
    {
        UnsubscribeEvents();
        EventBus<CustomBoundsCollider2D>.Register(onNewColliderSpawned);
    }

    protected override void UnsubscribeEvents()
    {
        EventBus<CustomBoundsCollider2D>.DeRegister();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private int findNrColliders()
    {
        int amount = FindObjectsByType<CustomBoundsCollider2D>(FindObjectsInactive.Exclude, FindObjectsSortMode.None).Length;
        nrColliders += amount;
        return amount;
    }

    private void ConfigureText()
    {
        if (text == null) return;
        text.text = $"Colliders: {nrColliders}";
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void IncrementColliderCount()
    {
        nrColliders++;
    }

    protected override void CheckReferences()
    {
        ReferenceValidator.CheckComponentForNull(ref text, gameObject, nameof(text));
    }
    
}