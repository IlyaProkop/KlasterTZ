using Cysharp.Threading.Tasks;
using VContainer;
using VContainer.Unity;
using Presentation.Abstractions;
using Domain.Infrastructure;

public class BootstrapStart : IStartable
{
    private readonly string _firstSceneName = "MainMenu";
    private readonly ISceneNavigator _navigator;
    private readonly ISceneCancellation _sceneCancellation;

    [Inject]
    public BootstrapStart(ISceneNavigator navigator, ISceneCancellation sceneCancellation)
    {
        _navigator = navigator;
        _sceneCancellation = sceneCancellation;
    }

    public void Start()
    {
        UniTask.Void(async () =>
        {
            await UniTask.NextFrame(_sceneCancellation.Token);
            await _navigator.LoadMainMenuAsync();
        });
    }
}


