using System.Collections.Generic;
using Cysharp.Threading.Tasks;

namespace Domain.Modules
{
    
    
    
    public interface IModuleManager
    {
        
        
        
        void RegisterModule(IModule module);
        
        
        
        
        T GetModule<T>() where T : class, IModule;
        
        
        
        
        IModule GetModule(string moduleId);
        
        
        
        
        IReadOnlyList<IModule> GetAllModules();
        
        
        
        
        UniTask InitializeAllModulesAsync();
        
        
        
        
        UniTask CleanupAllModulesAsync();
        
        
        
        
        bool IsModuleRegistered(string moduleId);
        
        
        
        
        bool IsModuleInitialized(string moduleId);
    }
}

