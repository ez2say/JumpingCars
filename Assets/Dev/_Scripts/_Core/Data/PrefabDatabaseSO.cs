using UnityEngine;
using Zenject;

[CreateAssetMenu(fileName = "PrefabDatabase", menuName = "Game/PrefabDatabase")]
public class PrefabDatabaseSO : ScriptableObject
{
    public GameObject RoadPrefab => _roadPrefab;
    public GameObject CarPrefab => _carPrefab;
    public GameObject PlayerPrefab => _playerPrefab;
    public GameConfigSO GameConfig => _gameConfig;


    [Header("Prefabs")]
    [SerializeField] private GameObject _roadPrefab;
    [SerializeField] private GameObject _carPrefab;
    [SerializeField] private GameObject _playerPrefab;

    [Header("Settings")]
    [SerializeField] private GameConfigSO _gameConfig;

}