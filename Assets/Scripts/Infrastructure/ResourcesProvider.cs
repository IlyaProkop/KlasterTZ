using System;
using Cysharp.Threading.Tasks;
using Domain.Infrastructure;
using Object = UnityEngine.Object;
using ILogger = Domain.Infrastructure.ILogger;

namespace Infrastructure.Resources
{
    
    
    
    public class ResourcesProvider : IResourceProvider
    {
        private readonly ILogger _logger;
        
        public ResourcesProvider(ILogger logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }
        
        public T Load<T>(string path) where T : Object
        {
            if (string.IsNullOrEmpty(path))
            {
                _logger.Warning("Attempted to load resource with null or empty path");
                return null;
            }
            
            try
            {
                var resource = UnityEngine.Resources.Load<T>(path);
                if (resource == null)
                {
                    _logger.Warning($"Resource not found: {path}");
                }
                else
                {
                    _logger.Debug($"Successfully loaded resource: {path}");
                }
                return resource;
            }
            catch (Exception ex)
            {
                _logger.Error($"Failed to load resource: {path}", ex);
                return null;
            }
        }

        public async UniTask<T> LoadAsync<T>(string path) where T : Object
        {
            if (string.IsNullOrEmpty(path))
            {
                _logger.Warning("Attempted to load resource async with null or empty path");
                return null;
            }
            
            try
            {
                var request = UnityEngine.Resources.LoadAsync<T>(path);
                if (request == null)
                {
                    _logger.Warning($"Failed to create load request for: {path}");
                    return null;
                }
                
                await request.ToUniTask();
                var resource = (T)request.asset;
                
                if (resource == null)
                {
                    _logger.Warning($"Resource not found: {path}");
                }
                else
                {
                    _logger.Debug($"Successfully loaded resource async: {path}");
                }
                
                return resource;
            }
            catch (Exception ex)
            {
                _logger.Error($"Failed to load resource async: {path}", ex);
                return null;
            }
        }
        
        public bool Exists(string path)
        {
            if (string.IsNullOrEmpty(path)) return false;
            
            try
            {
                var resource = UnityEngine.Resources.Load(path);
                var exists = resource != null;
                if (resource != null) UnityEngine.Resources.UnloadAsset(resource);
                return exists;
            }
            catch (Exception ex)
            {
                _logger.Error($"Failed to check resource existence: {path}", ex);
                return false;
            }
        }
        
        public void Unload(Object resource)
        {
            if (resource == null) return;
            
            try
            {
                UnityEngine.Resources.UnloadAsset(resource);
                _logger.Debug($"Successfully unloaded resource: {resource.name}");
            }
            catch (Exception ex)
            {
                _logger.Error($"Failed to unload resource: {resource.name}", ex);
            }
        }
    }
}



