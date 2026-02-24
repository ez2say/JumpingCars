using UnityEngine;
using Zenject;


public class GameManager : IInitializable, ITickable,IGameManager
{
    [Inject] private IPlayerView _player;
    [Inject] private IRoadManager _roadManager;
    [Inject] private IPoolManager _poolManager;
    [Inject] private ICameraController _cameraController;
    [Inject] private ICarSpawner _carSpawner;
    [Inject] private IInputWrapper _input;
    [Inject] private IScoreManager _scoreManager;

    private bool _isGameActive = true;

    public void Initialize()
    {
        StartNewGame();
        EventBus.Subscribe<PlayerCollisionEvent>(OnPlayerCollision);
    }

    private void StartNewGame()
    {
        _scoreManager.ResetScore();
        _carSpawner.ResetCars();
        _roadManager.ResetRoads();

        var startRoad = _roadManager.GetRoadAtHeight(0);
        _player.Initialize(startRoad);
        _player.transform.position = new Vector3(0, startRoad.RoadHeight, 0);

        _cameraController.SetTarget(_player.transform);
        _isGameActive = true;
    }

    public void Tick()
    {
        if (!_isGameActive) return;

        _player.Move();
        _player.CheckGround();
        _roadManager.UpdateRoads(_player.transform.position.y);

        IRoad currentRoad = _roadManager.GetRoadAtHeight(_player.transform.position.y);
        if (currentRoad != null)
        {
            _scoreManager.UpdateScore(currentRoad.RoadIndex);
        }

        _carSpawner.Tick();

        // Новая обработка прыжка
        _player.HandleJump(_input.IsJumpPressed(), _input.IsJumpHeld());
    }

    private void OnPlayerCollision(PlayerCollisionEvent evt)
    {
        _isGameActive = false;
        RespawnPlayer();
    }

    public void RespawnPlayer()
    {
        StartNewGame();
    }

    public void Dispose()
    {
        EventBus.Unsubscribe<PlayerCollisionEvent>(OnPlayerCollision);
    }
}