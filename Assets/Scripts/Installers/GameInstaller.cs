using UnityEngine;
using Zenject;

public class GameInstaller : MonoInstaller
{
    [field: SerializeField] public LevelConfig LevelConfig { get; private set; }

    public override void InstallBindings()
    {
        Bind<LevelService>();
        Bind<PlacementService>();

        Container.BindInstance(LevelConfig);
    }

    private void Bind<T>() where T : class
    {
        Container
            .BindInterfacesTo<T>()
            .AsSingle()
            .Lazy();
    }
}