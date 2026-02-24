using UnityEngine;

public interface IPoolManager
{
    void RegisterPrefab<T>(GameObject prefab) where T : IPoolable;
    T Spawn<T>() where T : IPoolable;
    void Despawn<T>(T obj) where T : IPoolable;
}