using Cysharp.Threading.Tasks;
using VContainer;

namespace Domain.Modules
{
    
    
    
    public interface IModule
    {
        
        
        
        string ModuleId { get; }
        
        
        
        
        string Version { get; }
        
        
        
        
        string[] Dependencies { get; }
        
        
        
        
        UniTask InitializeAsync();
        
        
        
        
        UniTask CleanupAsync();
        
        
        
        
        void RegisterServices(IContainerBuilder builder);
    }
}

