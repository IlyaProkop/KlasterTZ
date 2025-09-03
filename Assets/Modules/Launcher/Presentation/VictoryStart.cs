using UnityEngine;
using VContainer;
using VContainer.Unity;
using Presentation.Abstractions;
using Domain.Services;
using Domain.Infrastructure;
using Cysharp.Threading.Tasks;

using ILogger = Domain.Infrastructure.ILogger;

namespace Modules.Launcher.Presentation
{
    public class VictoryStart : IStartable
    {
        private readonly ISceneNavigator _navigator;
        private readonly ILogger _logger;
        private readonly IProgressService _progress;
        private readonly IResourceProvider _resources;
        private readonly ISceneCancellation _sceneCancellation;
        private readonly Application.UseCases.ProgressManagementUseCase _progressUseCases;

        [Inject]
        public VictoryStart(ISceneNavigator navigator, ILogger logger, IProgressService progress, IResourceProvider resources, ISceneCancellation sceneCancellation, Application.UseCases.ProgressManagementUseCase progressUseCases)
        {
            _navigator = navigator;
            _logger = logger;
            _progress = progress;
            _resources = resources;
            _sceneCancellation = sceneCancellation;
            _progressUseCases = progressUseCases;
        }
        public void Start()
        {
            CommonUI.EventSystemUtility.Ensure();
            Cysharp.Threading.Tasks.UniTask.Void(async () =>
            {
                var prefab = _resources.Load<GameObject>(Infrastructure.Constants.ResourcePaths.UI_VICTORY_LAYOUT);
                if (prefab == null)
                {
                    _logger?.Error("UI/VictoryViewLayout prefab not found in Resources/UI. Cannot build Victory UI.");
                    return;
                }

                var inst = Object.Instantiate(prefab);
                var layout = inst.GetComponent<VictoryViewLayout>();
                if (layout == null)
                {
                    _logger?.Error("VictoryViewLayout component is missing on VictoryViewLayout prefab.");
                    return;
                }

                var solved = _progress.GetLastSolvedOrder();
                var words = string.IsNullOrEmpty(solved) ? new string[0] : solved.Split('|');
                if (layout.title != null) layout.title.text = "Level Completed";
                if (layout.listText != null) layout.listText.text = string.Join("\n", words);
                if (layout.mainMenuButton != null) layout.mainMenuButton.onClick.AddListener(OnMainMenuButtonClicked);
                if (layout.nextLevelButton != null) layout.nextLevelButton.onClick.AddListener(OnNextLevelButtonClicked);
            });
        }
        private void OnMainMenuButtonClicked()
        {
            UniTask.Void(async () =>
            {
                try
                {
                    await _navigator.LoadMainMenuAsync();
                }
                catch (System.Exception ex)
                {
                    _logger?.Error("Failed to navigate to main menu", ex);
                }
            });
        }
        private void OnNextLevelButtonClicked()
        {
            UniTask.Void(async () =>
            {
                try
                {
                    var nextIndex = await _progressUseCases.GetNextPlayableLevelIndexAsync();
                    if (nextIndex < 0)
                    {                     
                        nextIndex = 0;
                    }
                    await _navigator.LoadGameAsync(nextIndex);
                }
                catch (System.Exception ex)
                {
                    _logger?.Error("Failed to navigate to next level", ex);
                }
            });
        }
    }
}


