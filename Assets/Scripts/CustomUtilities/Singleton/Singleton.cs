using System;
using UnityEngine;

public abstract class Singleton<T> : MonoBehaviour where T : MonoBehaviour
{
    protected static T instance = null;

    public static T Instance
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
    
    private void CheckSingleton(bool destroyGameObject = false)
    {
        if (instance == null) instance = FindAnyObjectByType<T>();
        else
        {
            if (instance == null) instance = CreateInstance();
            else
            {
                Debug.Log($"destroy singleton {typeof(T).Name}");
                Destroy(destroyGameObject ? gameObject : instance);
            }
        }
    }

    private static T CreateInstance()
    {
        T singleton = new GameObject().AddComponent<T>();
        singleton.name = singleton.ToString();
        return singleton;
    }

    public override string ToString()
    {
        return $"Singleton {typeof(T).Name} Auto Generated";
    }
}