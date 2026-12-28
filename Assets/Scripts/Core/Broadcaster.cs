using System;
using System.Collections.Generic;
using UnityEngine;

public interface IBroadcaster
{
    void Add<T>(Action<T> listener);
    void Remove<T>(Action<T> listener);
    void Broadcast<T>(T eventArgs);
}

public class Broadcaster : IBroadcaster
{
    private readonly Dictionary<Type, Delegate> _listeners = new Dictionary<Type, Delegate>();

    public void Add<T>(Action<T> listener)
    {
        var type = typeof(T);
        if (!_listeners.ContainsKey(type))
            _listeners[type] = listener;
        else
            _listeners[type] = Delegate.Combine(_listeners[type], listener);
    }

    public void Remove<T>(Action<T> listener)
    {
        var type = typeof(T);
        if (_listeners.ContainsKey(type))
        {
            var currentDel = _listeners[type];
            currentDel = Delegate.Remove(currentDel, listener);
            
            if (currentDel == null)
                _listeners.Remove(type);
            else
                _listeners[type] = currentDel;
        }
    }

    public void Broadcast<T>(T eventArgs)
    {
        var type = typeof(T);
        if (_listeners.TryGetValue(type, out var currentDel))
        {
            foreach (var handler in currentDel.GetInvocationList())
            {
                try
                {
                    ((Action<T>)handler)(eventArgs);
                }
                catch (Exception e)
                {
                    Debug.LogError($"[Broadcaster] Errore in un listener di {type.Name}: {e}");
                }
            }
        }
    }
}
