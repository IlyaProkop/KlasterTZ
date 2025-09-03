using System.Linq;
using Application.UseCases;
using Domain.Infrastructure;
using UnityEngine;
using VContainer;
using VContainer.Unity;
using Presentation.Abstractions;
using Cysharp.Threading.Tasks;

using Infrastructure.Events;

namespace Modules.Launcher.Presentation
{
    public class MainMenuStart : IStartable
    {
        private readonly LevelManagementUseCase _levelUseCases;
        private readonly ProgressManagementUseCase _progressUseCases;
        private readonly ISceneNavigator _navigator;
        private readonly Domain.Infrastructure.ILogger _logger;
        private readonly IResourceProvider _resources;
        private readonly ISceneCancellation _sceneCancellation;

        [Inject]
        public MainMenuStart(LevelManagementUseCase levelUseCases, ProgressManagementUseCase progressUseCases, ISceneNavigator navigator, Domain.Infrastructure.ILogger logger, IResourceProvider resources, ISceneCancellation sceneCancellation)
        {
            _levelUseCases = levelUseCases;
            _progressUseCases = progressUseCases;
            _navigator = navigator;
            _logger = logger;
            _resources = resources;
            _sceneCancellation = sceneCancellation;
        }
        public void Start()
        {
            CommonUI.EventSystemUtility.Ensure();
            Cysharp.Threading.Tasks.UniTask.Void(async () =>
            {
                var levels = await _levelUseCases.GetAllLevelsAsync();
                var levelIds = levels.Select(l => l.Id).ToList();

                var prefab = _resources.Load<GameObject>(Infrastructure.Constants.ResourcePaths.UI_MAIN_MENU_LAYOUT);
                if (prefab == null)
                {
                    _logger?.Error("UI/MainMenuViewLayout prefab not found in Resources/UI. Cannot build Main Menu UI.");
                    return;
                }

                var inst = Object.Instantiate(prefab);
                var layout = inst.GetComponent<MainMenuViewLayout>();
                if (layout == null)
                {
                    _logger?.Error("MainMenuViewLayout component is missing on MainMenuViewLayout prefab.");
                    return;
                }

                if (layout.progressText != null)
                {
                    var progressDto = await _progressUseCases.GetProgressAsync(new Application.Queries.GetProgressQuery(false, true));
                    var completed = progressDto.CompletedLevelsCount;
                    var total = levelIds?.Count ?? 0;
                    layout.progressText.text = $"Completed: {completed}/{total}";
                    GameEvents.ProgressUpdated(completed, total);
                }
                if (layout.playButton != null)
                {
                    layout.playButton.onClick.AddListener(OnPlayButtonClicked);
                }
            });
        }
        private void OnPlayButtonClicked()
        {
            UniTask.Void(async () =>
            {
                try
                {
                    var nextIndex = await _progressUseCases.GetNextPlayableLevelIndexAsync();
                    await _navigator.LoadGameAsync(nextIndex);
                }
                catch (System.Exception ex)
                {
                    _logger?.Error("Failed to start game", ex);
                }
            });
        }
    }
}


