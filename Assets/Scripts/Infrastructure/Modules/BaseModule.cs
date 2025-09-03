using System;
using Cysharp.Threading.Tasks;
using VContainer;
using Domain.Modules;
using Domain.Infrastructure;

namespace Infrastructure.Modules
{
    
    
    
    public abstract class BaseModule : IModule
    {
        protected readonly ILogger Logger;
        
        public abstract string ModuleId { get; }
        public abstract string Version { get; }
        public virtual string[] Dependencies => Array.Empty<string>();
        
        protected bool IsInitialized { get; private set; }
        
        protected BaseModule(ILogger logger)
        {
            Logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }
        
        public virtual async UniTask InitializeAsync()
        {
            if (IsInitialized)
            {
                Logger.Warning($"Module {ModuleId} is already initialized");
                return;
            }
            
            try
            {
                Logger.Info($"Initializing module: {ModuleId}");
                await OnInitializeAsync();
                IsInitialized = true;
                Logger.Info($"Module initialized successfully: {ModuleId}");
            }
            catch (Exception ex)
            {
                Logger.Error($"Failed to initialize module: {ModuleId}", ex);
                throw;
            }
        }
        
        public virtual async UniTask CleanupAsync()
        {
            if (!IsInitialized)
            {
                Logger.Warning($"Module {ModuleId} is not initialized");
                return;
            }
            
            try
            {
                Logger.Info($"Cleaning up module: {ModuleId}");
                await OnCleanupAsync();
                IsInitialized = false;
                Logger.Info($"Module cleaned up successfully: {ModuleId}");
            }
            catch (Exception ex)
            {
                Logger.Error($"Failed to cleanup module: {ModuleId}", ex);
                throw;
            }
        }
        
        public virtual void RegisterServices(IContainerBuilder builder)
        {
            try
            {
                Logger.Debug($"Registering services for module: {ModuleId}");
                OnRegisterServices(builder);
                Logger.Debug($"Services registered for module: {ModuleId}");
            }
            catch (Exception ex)
            {
                Logger.Error($"Failed to register services for module: {ModuleId}", ex);
                throw;
            }
        }
        
        
        
        
        protected virtual UniTask OnInitializeAsync()
        {
            return UniTask.CompletedTask;
        }
        
        
        
        
        protected virtual UniTask OnCleanupAsync()
        {
            return UniTask.CompletedTask;
        }
        
        
        
        
        protected virtual void OnRegisterServices(IContainerBuilder builder)
        {
            
        }
    }
}

