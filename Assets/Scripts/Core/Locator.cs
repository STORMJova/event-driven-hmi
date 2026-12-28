using System;
using System.Collections.Generic;

public class Locator
{
    private readonly Dictionary<Type, object> _registry = new Dictionary<Type, object>();

    public void Add<T>(T instance)
    {
        var type = typeof(T);
        if (_registry.ContainsKey(type))
        {
            throw new Exception($"[Locator] Il tipo {type} è già registrato!");
        }
        _registry[type] = instance;
    }

    public T Get<T>()
    {
        var type = typeof(T);
        if (!_registry.ContainsKey(type))
        {
            throw new Exception($"[Locator] Il tipo {type} non è registrato. Assicurati di averlo aggiunto nell'inizializzazione.");
        }
        return (T)_registry[type];
    }
}