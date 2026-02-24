using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class RoadManager : IRoadManager
{
    [Inject] private IPoolManager _poolManager;
    [Inject] private GameConfigSO _gameConfig;

    private List<IRoad> _activeRoads = new List<IRoad>();
    private float _currentTopRoadHeight;
    private float _currentBottomRoadHeight;
    private int _nextRoadIndex = 0;

    public float CurrentTopRoadHeight => _currentTopRoadHeight;

    public void Initialize()
    {
        _nextRoadIndex = 0;
        for (int i = 0; i < _gameConfig.VisibleRoadCount; i++)
        {
            CreateRoadAtHeight(i * _gameConfig.RoadHeight);
        }

        _currentTopRoadHeight = (_gameConfig.VisibleRoadCount - 1) * _gameConfig.RoadHeight;
        _currentBottomRoadHeight = 0;

        Debug.Log($"RoadManager initialized with {_activeRoads.Count} roads");
    }

    private void CreateRoadAtHeight(float height)
    {
        var road = _poolManager.Spawn<RoadView>();
        road.Initialize(_nextRoadIndex, height);
        _activeRoads.Add(road);
        road.SpawnCar();

        _nextRoadIndex++;
    }

    public void UpdateRoads(float playerHeight)
    {
        if (playerHeight > _currentTopRoadHeight - _gameConfig.RoadHeight * 2)
        {
            AddRoadAbove();
        }

        if (playerHeight > _currentBottomRoadHeight + _gameConfig.RoadHeight * 3)
        {
            RemoveBottomRoad();
        }
    }

    private void AddRoadAbove()
    {
        _currentTopRoadHeight += _gameConfig.RoadHeight;
        CreateRoadAtHeight(_currentTopRoadHeight);
    }

    private void RemoveBottomRoad()
    {
        if (_activeRoads.Count <= _gameConfig.VisibleRoadCount)
        {
            return;
        }

        var bottomRoad = _activeRoads[0];
        _activeRoads.RemoveAt(0);
        _poolManager.Despawn((RoadView)bottomRoad);
        _currentBottomRoadHeight += _gameConfig.RoadHeight;
    }

    public IRoad GetRoadAtHeight(float height)
    {
        foreach (var road in _activeRoads)
        {
            if (Mathf.Abs(road.RoadHeight - height) < 0.1f)
                return road;
        }
        return null;
    }

    public IRoad GetRoadByIndex(int index)
    {
        foreach (var road in _activeRoads)
        {
            if (road.RoadIndex == index)
                return road;
        }
        return null;
    }

    public void ResetRoads()
    {
        foreach (var road in _activeRoads)
        {
            _poolManager.Despawn((RoadView)road);
        }
        _activeRoads.Clear();
        Initialize();
    }
}