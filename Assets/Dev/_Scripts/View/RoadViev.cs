using TMPro;
using UnityEngine;
using Zenject;

public class RoadView : MonoBehaviour, IPoolable, IRoad
{
    [Inject] private IPoolManager _poolManager;
    [Inject] private GameConfigSO _gameConfig;

    [SerializeField] private Transform _carSpawnPoint;
    [SerializeField] private Collider2D _roadCollider;
    [SerializeField] private TextMeshPro _indexText;

    private int _roadIndex;
    private float _roadHeight;
    private ICarView _currentCar;

    public int RoadIndex => _roadIndex;
    public float RoadHeight => _roadHeight;
    public Transform CarSpawnPoint => _carSpawnPoint;
    public Collider2D RoadCollider => _roadCollider;

    public void Initialize(int index, float height)
    {
        _roadIndex = index;
        _roadHeight = height;

        var pos = transform.position;
        pos.y = height;
        transform.position = pos;


        _indexText.text = _roadIndex.ToString();
        _indexText.color = Color.black;
    }

    public void SpawnCar()
    {
        if (_roadIndex < 0) return;
        if (_currentCar != null) return;

        if (Random.value < _gameConfig.CarSpawnChance)
        {
            _currentCar = _poolManager.Spawn<ICarView>();
            _currentCar.Initialize(this, Random.value > 0.5f);
            Debug.Log($"Car spawned on road {_roadIndex}");
        }
    }

    public void DespawnCar()
    {
        if (_currentCar != null)
        {
            _poolManager.Despawn(_currentCar);
            _currentCar = null;
        }
    }

    public void OnSpawn()
    {
        gameObject.SetActive(true);
    }

    public void OnDespawn()
    {
        DespawnCar();
        gameObject.SetActive(false);
    }
}