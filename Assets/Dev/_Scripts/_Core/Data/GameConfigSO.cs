using UnityEngine;

[CreateAssetMenu(fileName = "GameConfig", menuName = "Game/GameConfig")]
public class GameConfigSO : ScriptableObject
{
    public float RoadHeight => _roadHeight;
    public int VisibleRoadCount => _visibleRoadCount;
    public float RoadWidth => _roadWidth;
    public float PlayerSpeed => _playerSpeed;
    public float GravityScale => _gravityScale;
    public float CarSpeed => _carSpeed;
    public float CarSpawnChance => _carSpawnChance;
    public int MinCarSpawnRoad => _minCarSpawnRoad;
    public float CameraFollowSpeed => _cameraFollowSpeed;
    public float CameraVerticalOffset => _cameraVerticalOffset;
    public float CarSpeedIncreasePerLevel => _carSpeedIncreasePerLevel;
    public int CarSpeedIncreaseInterval => _carSpeedIncreaseInterval;
    public float TapJumpForce => _tapJumpForce;
    public float HoldJumpForce => _holdJumpForce;


    [Header("Jump Settings")]
    [SerializeField] private float _tapJumpForce = 8f;
    [SerializeField] private float _holdJumpForce = 15f;

    [Header("Road Settings")]
    [SerializeField] private float _roadHeight = 2f;
    [SerializeField] private int _visibleRoadCount = 8;
    [SerializeField] private float _roadWidth = 10f;

    [Header("Player Settings")]
    [SerializeField] private float _playerSpeed = 5f;
    [SerializeField] private float _gravityScale = 2f;

    [Header("Car Settings")]
    [SerializeField] private float _carSpeed = 3f;
    [SerializeField] private float _carSpeedIncreasePerLevel = 0.5f;
    [SerializeField] private int _carSpeedIncreaseInterval = 5;
    [SerializeField] private float _carSpawnChance = 0.3f;
    [SerializeField] private int _minCarSpawnRoad = 1;

    [Header("Camera Settings")]
    [SerializeField] private float _cameraFollowSpeed = 5f;
    [SerializeField] private float _cameraVerticalOffset = 2f;

}