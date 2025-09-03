using Cysharp.Threading.Tasks;

namespace Domain.Infrastructure
{
    
    
    
    public interface IProgressStore
    {
        
        
        
        UniTask<string> LoadAsync();
        
        
        
        
        UniTask SaveAsync(string data);
        
        
        
        
        UniTask<bool> ExistsAsync();
        
        
        
        
        UniTask ClearAsync();
    }
}



