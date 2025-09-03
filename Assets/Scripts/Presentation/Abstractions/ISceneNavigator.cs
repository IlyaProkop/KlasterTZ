using System;
using Cysharp.Threading.Tasks;

namespace Presentation.Abstractions
{
    
    
    
    public interface ISceneNavigator
    {
        
        
        
        UniTask LoadMainMenuAsync();
        
        
        
        
        UniTask LoadGameAsync();
        
        
        
        
        UniTask LoadVictoryAsync();
        
        
        
        
        UniTask LoadGameAsync(string levelId);
        
        
        
        
        UniTask LoadGameAsync(int levelIndex);
        
        
        
        
        string GetCurrentScene();
        
        
        
        
        event Action<string> OnSceneChanged;

        
        
        
        T GetSceneParameter<T>(string key, T defaultValue = default);
    }
}



