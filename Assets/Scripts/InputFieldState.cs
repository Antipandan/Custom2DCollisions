using System;
using System.Runtime.CompilerServices;
using CustomUtility;
using TMPro;
using UnityEngine;

public class InputFieldState : MonoBehaviour
{
    [SerializeField] private TMP_InputField inputField;

    private void Awake()
    {
        CheckReferences();
    }

    private void OnEnable()
    {
        SubscribeEvents();
    }

    private void OnDisable()
    {
        UnsubscribeEvents();
    }

    private void SubscribeEvents()
    {
        UnsubscribeEvents();
        inputField.onValueChanged.AddListener(ChangeStateNumber);
    }

    private void UnsubscribeEvents()
    {
        inputField.onValueChanged.RemoveListener(ChangeStateNumber);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void ChangeStateNumber(string stateNumber)
    {
        ColliderSpawner.Instance.ChangeStateNumber(stateNumber);
    }

    private void CheckReferences()
    {
        ReferenceValidator.CheckComponentForNull(ref inputField, gameObject, nameof(inputField));
    }
}