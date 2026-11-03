using System;
using UnityEngine;

public abstract class Singleton<T> : MonoBehaviour where T : MonoBehaviour
{
    private static Singleton<T> instance = null;

    protected virtual void Awake()
    {
        CheckSingleton();
    }
    
    private void CheckSingleton()
    {
        if (instance == null) instance = FindAnyObjectByType<Singleton<T>>();
        if (instance == null) instance = new GameObject(ToString()).AddComponent<Singleton<T>>();
    }

    public override string ToString()
    {
        return $"Singleton {typeof(T).Name} Auto Generated";
    }
}