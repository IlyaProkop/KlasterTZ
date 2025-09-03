using Application.UseCases;
using Domain.Infrastructure;
using Modules.WordClusters.Gameplay;
using UnityEngine;
using VContainer;
using VContainer.Unity;
using Cysharp.Threading.Tasks;

namespace Modules.WordClusters.Presentation
{
    public class GameStart : IStartable
    {
        private readonly LevelManagementUseCase _useCases;
        private readonly IGameplayValidator _validator;
        private readonly GamePresenter _presenter;
        private readonly IResourceProvider _resources;
        private readonly ISceneCancellation _sceneCancellation;

        [Inject]
        public GameStart(LevelManagementUseCase useCases, IGameplayValidator validator, GamePresenter presenter, IResourceProvider resources, ISceneCancellation sceneCancellation)
        {
            _useCases = useCases;
            _validator = validator;
            _presenter = presenter;
            _resources = resources;
            _sceneCancellation = sceneCancellation;
        }

        public void Start()
        {
            var prefab = _resources.Load<GameObject>("UI/GameView");
            GameView view;
            if (prefab != null)
            {
                var inst = Object.Instantiate(prefab);
                view = inst.GetComponentInChildren<GameView>(true) ?? inst.AddComponent<GameView>();
            }
            else
            {
                var go = new GameObject("GameView");
                view = go.AddComponent<GameView>();
            }
            UniTask.Void(async () => { await _presenter.InitializeAsync(view); });
        }
    }
}


