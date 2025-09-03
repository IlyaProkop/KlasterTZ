using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using Domain.Modules;
using Domain.Infrastructure;

namespace Infrastructure.Modules
{
    
    
    
    public class ModuleManager : IModuleManager
    {
        private readonly Dictionary<string, IModule> _modules = new Dictionary<string, IModule>();
        private readonly HashSet<string> _initializedModules = new HashSet<string>();
        private readonly ILogger _logger;
        
        public ModuleManager(ILogger logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }
        
        public void RegisterModule(IModule module)
        {
            if (module == null)
                throw new ArgumentNullException(nameof(module));
                
            if (_modules.ContainsKey(module.ModuleId))
                throw new InvalidOperationException($"Module with ID '{module.ModuleId}' is already registered");
                
            _modules[module.ModuleId] = module;
            _logger.Info($"Module registered: {module.ModuleId} v{module.Version}");
        }
        
        public T GetModule<T>() where T : class, IModule
        {
            return _modules.Values.OfType<T>().FirstOrDefault();
        }
        
        public IModule GetModule(string moduleId)
        {
            _modules.TryGetValue(moduleId, out var module);
            return module;
        }
        
        public IReadOnlyList<IModule> GetAllModules()
        {
            return _modules.Values.ToList().AsReadOnly();
        }
        
        public async UniTask InitializeAllModulesAsync()
        {
            try
            {
                _logger.Info("Starting module initialization...");
                
                var sortedModules = TopologicalSort(_modules.Values);
                
                foreach (var module in sortedModules)
                {
                    if (_initializedModules.Contains(module.ModuleId))
                        continue;
                        
                    _logger.Info($"Initializing module: {module.ModuleId}");
                    await module.InitializeAsync();
                    _initializedModules.Add(module.ModuleId);
                    _logger.Info($"Module initialized: {module.ModuleId}");
                }
                
                _logger.Info($"All modules initialized successfully. Total: {_initializedModules.Count}");
            }
            catch (Exception ex)
            {
                _logger.Error("Failed to initialize modules", ex);
                throw;
            }
        }
        
        public async UniTask CleanupAllModulesAsync()
        {
            try
            {
                _logger.Info("Starting module cleanup...");
                
                
                var sortedModules = TopologicalSort(_modules.Values).AsEnumerable().Reverse().ToList();
                
                foreach (var module in sortedModules)
                {
                    if (!_initializedModules.Contains(module.ModuleId))
                        continue;
                        
                    try
                    {
                        _logger.Info($"Cleaning up module: {module.ModuleId}");
                        await module.CleanupAsync();
                        _initializedModules.Remove(module.ModuleId);
                        _logger.Info($"Module cleaned up: {module.ModuleId}");
                    }
                    catch (Exception ex)
                    {
                        _logger.Error($"Failed to cleanup module: {module.ModuleId}", ex);
                    }
                }
                
                _logger.Info("Module cleanup completed");
            }
            catch (Exception ex)
            {
                _logger.Error("Failed to cleanup modules", ex);
                throw;
            }
        }
        
        public bool IsModuleRegistered(string moduleId)
        {
            return _modules.ContainsKey(moduleId);
        }
        
        public bool IsModuleInitialized(string moduleId)
        {
            return _initializedModules.Contains(moduleId);
        }
        
        
        
        
        private List<IModule> TopologicalSort(IEnumerable<IModule> modules)
        {
            var result = new List<IModule>();
            var visited = new HashSet<string>();
            var visiting = new HashSet<string>();
            var moduleDict = modules.ToDictionary(m => m.ModuleId);
            
            foreach (var module in modules)
            {
                if (!visited.Contains(module.ModuleId))
                {
                    Visit(module, moduleDict, visited, visiting, result);
                }
            }
            
            return result;
        }
        
        private void Visit(IModule module, Dictionary<string, IModule> moduleDict, 
            HashSet<string> visited, HashSet<string> visiting, List<IModule> result)
        {
            if (visiting.Contains(module.ModuleId))
                throw new InvalidOperationException($"Circular dependency detected involving module: {module.ModuleId}");
                
            if (visited.Contains(module.ModuleId))
                return;
                
            visiting.Add(module.ModuleId);
            
            foreach (var dependencyId in module.Dependencies ?? Array.Empty<string>())
            {
                if (moduleDict.TryGetValue(dependencyId, out var dependency))
                {
                    Visit(dependency, moduleDict, visited, visiting, result);
                }
                else
                {
                    _logger.Warning($"Module dependency not found: {dependencyId} (required by {module.ModuleId})");
                }
            }
            
            visiting.Remove(module.ModuleId);
            visited.Add(module.ModuleId);
            result.Add(module);
        }
    }
}

