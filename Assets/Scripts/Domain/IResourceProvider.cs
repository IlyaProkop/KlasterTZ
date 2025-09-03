using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Domain.Infrastructure
{
    
    
    
    public interface IResourceProvider
    {
        
        
        
        T Load<T>(string path) where T : Object;
        
        
        
        
        UniTask<T> LoadAsync<T>(string path) where T : Object;
        
        
        
        
        bool Exists(string path);
        
        
        
        
        void Unload(Object resource);
    }
}



