using System;
using System.Collections.Generic;

public static class EventBus
{
    private static Dictionary<Type, Delegate> _events = new Dictionary<Type, Delegate>();

    public static void Subscribe<T>(Action<T> handler)
    {
        var type = typeof(T);
        if (_events.ContainsKey(type))
        {
            _events[type] = Delegate.Combine(_events[type], handler);
        }
        else
        {
            _events[type] = handler;
        }
    }

    public static void Unsubscribe<T>(Action<T> handler)
    {
        var type = typeof(T);
        if (_events.ContainsKey(type))
        {
            _events[type] = Delegate.Remove(_events[type], handler);
        }
    }

    public static void Raise<T>(T eventData)
    {
        var type = typeof(T);
        if (_events.ContainsKey(type))
        {
            (_events[type] as Action<T>)?.Invoke(eventData);
        }
    }
}