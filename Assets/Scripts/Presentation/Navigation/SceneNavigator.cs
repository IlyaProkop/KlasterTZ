using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine.SceneManagement;
using Presentation.Abstractions;
using Domain.Infrastructure;

namespace Presentation.Navigation
{
    
    
    
    public class SceneNavigator : ISceneNavigator
    {
        private readonly ILogger _logger;
        private readonly Dictionary<string, object> _sceneParameters = new Dictionary<string, object>();
        
        public event Action<string> OnSceneChanged;
        
        public SceneNavigator(ILogger logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            SceneManager.sceneLoaded += OnSceneLoadedHandler;
        }
        
        public UniTask LoadMainMenuAsync() => LoadSceneAsync("MainMenu");
        
        public UniTask LoadGameAsync() => LoadSceneAsync("Game");
        
        public UniTask LoadVictoryAsync() => LoadSceneAsync("Victory");
        
        public UniTask LoadGameAsync(string levelId)
        {
            SetSceneParameter("LevelId", levelId);
            return LoadSceneAsync("Game");
        }
        
        public UniTask LoadGameAsync(int levelIndex)
        {
            SetSceneParameter("LevelIndex", levelIndex);
            return LoadSceneAsync("Game");
        }
        
        public string GetCurrentScene()
        {
            return SceneManager.GetActiveScene().name;
        }
        
        
        
        
        public void SetSceneParameter(string key, object value)
        {
            _sceneParameters[key] = value;
            _logger.Debug($"Scene parameter set: {key} = {value}");
        }
        
        
        
        
        public T GetSceneParameter<T>(string key, T defaultValue = default)
        {
            if (_sceneParameters.TryGetValue(key, out var value) && value is T typedValue)
            {
                return typedValue;
            }
            return defaultValue;
        }
        
        
        
        
        public void ClearSceneParameters()
        {
            _sceneParameters.Clear();
            _logger.Debug("Scene parameters cleared");
        }
        
        private async UniTask LoadSceneAsync(string sceneName)
        {
            try
            {
                _logger.Info($"Loading scene: {sceneName}");
                
                var operation = SceneManager.LoadSceneAsync(sceneName);
                if (operation == null)
                {
                    _logger.Error($"Failed to create load operation for scene: {sceneName}");
                    return;
                }
                
                await operation.ToUniTask();
                _logger.Info($"Scene loaded successfully: {sceneName}");
            }
            catch (Exception ex)
            {
                _logger.Error($"Failed to load scene: {sceneName}", ex);
                throw;
            }
        }
        
        private void OnSceneLoadedHandler(Scene scene, LoadSceneMode mode)
        {
            _logger.Info($"Scene loaded event: {scene.name}");
            OnSceneChanged?.Invoke(scene.name);
        }
        
        ~SceneNavigator()
        {
            SceneManager.sceneLoaded -= OnSceneLoadedHandler;
        }
    }
}



