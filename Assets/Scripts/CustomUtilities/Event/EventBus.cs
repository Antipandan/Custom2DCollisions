using System;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public static class EventBus<T>
{
    private static readonly Dictionary<Type, IEventBindings<T>> bindings = new Dictionary<Type, IEventBindings<T>>();

    public static void Register(IEventBindings<T> binding)
    {
        bindings.Add(typeof(T), binding); 
    }

    public static void DeRegister()
    {
        bindings.Remove(typeof(T));
    }

    public static void Raise(T arg)
    {
        IEventBindings<T> binding = bindings[typeof(T)];
        if (binding == null) return;
        binding.PublishOnEvent(arg);
        binding.PublishOnEventNoArgs();
    }

    public static void Raise()
    {
        IEventBindings<T> binding = bindings[typeof(T)];
        binding?.PublishOnEventNoArgs();
    }
    
    private static void HandleClearing()
    {
        SceneManager.sceneUnloaded -= ClearAllBindings;
        SceneManager.sceneUnloaded += ClearAllBindings;
    }

    private static void ClearAllBindings(Scene scene)
    {
        bindings.Clear();
    }
}