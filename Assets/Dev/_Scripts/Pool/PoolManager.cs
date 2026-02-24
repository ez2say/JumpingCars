using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class PoolManager : IPoolManager
{
    [Inject] private DiContainer _container;
    [Inject(Id = "RoadPrefab")] private GameObject _roadPrefab;
    [Inject(Id = "CarPrefab")] private GameObject _carPrefab;

    private Dictionary<System.Type, Queue<IPoolable>> _pools = new();
    private Dictionary<System.Type, GameObject> _prefabs = new();

    [Inject]
    public void Construct()
    {
        RegisterPrefab<RoadView>(_roadPrefab);
        RegisterPrefab<ICarView>(_carPrefab);
    }

    public void RegisterPrefab<T>(GameObject prefab) where T : IPoolable
    {
        var type = typeof(T);
        _prefabs[type] = prefab;
        _pools[type] = new Queue<IPoolable>();
        Debug.Log($"Registered prefab for {type}");
    }

    public T Spawn<T>() where T : IPoolable
    {
        var type = typeof(T);

        if (_pools[type].Count > 0)
        {
            T obj = (T)_pools[type].Dequeue();
            _container.Inject(obj);
            obj.OnSpawn();
            return obj;
        }

        T newObj = _container.InstantiatePrefabForComponent<T>(_prefabs[type]);
        newObj.OnSpawn();
        return newObj;
    }
    public void Despawn<T>(T obj) where T : IPoolable
    {
        obj.OnDespawn();
        var type = typeof(T);
        if (!_pools.ContainsKey(type))
        {
            _pools[type] = new Queue<IPoolable>();
        }
        _pools[type].Enqueue(obj);

        var transform = (obj as MonoBehaviour)?.transform;
        if (transform != null)
        {
            transform.position = Vector3.zero;
        }
    }
}