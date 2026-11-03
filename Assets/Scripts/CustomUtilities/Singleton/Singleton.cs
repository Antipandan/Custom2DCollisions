using System;
using UnityEngine;

public abstract class Singleton<T> : MonoBehaviour where T : MonoBehaviour
{
    private static Singleton<T> instance = null;

    public static Singleton<T> Instance
    {
        get
        {
            if (instance == null) instance = CreateInstance();
            return instance;
        }
        
    }

    protected virtual void Awake()
    {
        CheckSingleton();
    }
    
    private void CheckSingleton()
    {
        if (instance == null) instance = FindAnyObjectByType<Singleton<T>>();
        if (instance == null) instance = CreateInstance();
    }

    private static Singleton<T> CreateInstance()
    {
        Singleton<T> singleton = new GameObject().AddComponent<Singleton<T>>();
        singleton.name = singleton.ToString();
        return singleton;
    }

    public override string ToString()
    {
        return $"Singleton {typeof(T).Name} Auto Generated";
    }
}