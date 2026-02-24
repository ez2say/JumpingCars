using Unity.Cinemachine;
using UnityEngine;
using Zenject;

public class GameInstaller : MonoInstaller
{
    [SerializeField] private PrefabDatabaseSO _prefabDatabase;
    [SerializeField] private CinemachineCamera _camera;

    public override void InstallBindings()
    {
        Container.BindInstance(_prefabDatabase).AsSingle();
        Container.BindInstance(_prefabDatabase.GameConfig).AsSingle();

        Container.Bind<GameObject>().WithId("RoadPrefab").FromInstance(_prefabDatabase.RoadPrefab);
        Container.Bind<GameObject>().WithId("CarPrefab").FromInstance(_prefabDatabase.CarPrefab);
        Container.Bind<GameObject>().WithId("PlayerPrefab").FromInstance(_prefabDatabase.PlayerPrefab);

        Container.Bind<IPoolManager>().To<PoolManager>().AsSingle();
        Container.Bind<IRoadManager>().To<RoadManager>().AsSingle();
        Container.Bind<ICameraController>().To<CinemachineCameraController>().AsSingle()
            .WithArguments(_camera);
        Container.Bind<IInputWrapper>().To<InputWrapper>().AsSingle();

        Container.Bind<IScoreManager>().To<ScoreManager>().AsSingle();
        Container.Bind<IGameUIController>().To<GameUIController>().FromComponentInHierarchy().AsSingle();

        Container.Bind<ICarSpawner>().To<CarSpawner>().AsSingle(); ;
        Container.BindInterfacesAndSelfTo<GameManager>().AsSingle();

        Container.Bind<IPlayerView>().To<PlayerView>()
            .FromComponentInNewPrefab(_prefabDatabase.PlayerPrefab)
            .AsSingle()
            .NonLazy();
    }
}