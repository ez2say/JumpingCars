using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class CarSpawner : ICarSpawner
{
    private List<CarView> _activeCars = new List<CarView>();

    [Inject] private GameConfigSO _gameConfig;
    [Inject] private IRoadManager _roadManager;
    private float _currentCarSpeed;

    public void RegisterCar(CarView car)
    {
        if (!_activeCars.Contains(car))
        {
            _activeCars.Add(car);
            UpdateCarSpeed();
        }
    }

    public void UnregisterCar(CarView car)
    {
        _activeCars.Remove(car);
        Debug.Log($"Car unregistered. Total cars: {_activeCars.Count}");
    }

    private void UpdateCarSpeed()
    {
        int maxRoadIndex = 0;
        foreach (var car in _activeCars)
        {
            if (car != null && car.GetCurrentRoad() != null)
            {
                int roadIndex = car.GetCurrentRoad().RoadIndex;
                if (roadIndex > maxRoadIndex)
                    maxRoadIndex = roadIndex;
            }
        }

        int level = maxRoadIndex / _gameConfig.CarSpeedIncreaseInterval;
        _currentCarSpeed = _gameConfig.CarSpeed + (level * _gameConfig.CarSpeedIncreasePerLevel);

        foreach (var car in _activeCars)
        {
            if (car != null)
                car.SetSpeed(_currentCarSpeed);
        }
    }

    public void Tick()
    {
        for (int i = _activeCars.Count - 1; i >= 0; i--)
        {
            if (_activeCars[i] != null && _activeCars[i].gameObject.activeInHierarchy)
            {
                _activeCars[i].Move();
            }
            else
            {
                _activeCars.RemoveAt(i);
            }
        }
    }

    public void ResetCars()
    {
        _activeCars.Clear();
    }

    public void UpdateSpeedBasedOnRoadIndex(int roadIndex)
    {
        if (roadIndex % _gameConfig.CarSpeedIncreaseInterval == 0)
        {
            int level = roadIndex / _gameConfig.CarSpeedIncreaseInterval;
            _currentCarSpeed = _gameConfig.CarSpeed + (level * _gameConfig.CarSpeedIncreasePerLevel);

            foreach (var car in _activeCars)
            {
                if (car != null)
                    car.SetSpeed(_currentCarSpeed);
            }

            Debug.Log($"Car speed updated to {_currentCarSpeed} at road index {roadIndex}");
        }
    }
}