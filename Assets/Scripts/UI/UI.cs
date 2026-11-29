using System;
using CustomUtility;
using TMPro;
using UnityEngine;

public class UI : MonoBehaviour
{
    [SerializeField] private IntersectionCollisionStrategy[] strats;
    [SerializeField] private TMP_Dropdown selectCollisionStrategies;
    [SerializeField] private CollisionDetection currentCollisionDetectionMethod;
    private static UI instance;
    
    public CollisionDetection CurrentCollisionDetectionMethod
    {
        get => currentCollisionDetectionMethod;
    }

    public static UI Instance
    {
        get => instance;
    }

    private void Awake()
    {
        CheckReferences();
        CheckSingleton();
    }

    private void CheckSingleton()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    private void OnEnable()
    {
        ChangeStrat(0);
        SubscribeEvents();
    }

    private void OnDisable()
    {
        UnsubscribeEvents();
    }

    private void CheckReferences()
    {
        ReferenceValidator.CheckComponentForNull(ref selectCollisionStrategies, gameObject, nameof(selectCollisionStrategies));
        ReferenceValidator.CheckObjectForNull(ref strats, gameObject, nameof(strats));
    }

    private void ChangeStrat(int index)
    {
        currentCollisionDetectionMethod.CollisionStrategy = strats[index];
    }

    private void SubscribeEvents()
    {
        UnsubscribeEvents();
        selectCollisionStrategies.onValueChanged.AddListener(ChangeStrat);
    }

    private void UnsubscribeEvents()
    {
        selectCollisionStrategies.onValueChanged.RemoveListener(ChangeStrat);
    }
}