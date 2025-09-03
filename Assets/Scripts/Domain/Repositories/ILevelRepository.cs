using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Domain.Entities;

namespace Domain.Repositories
{
    
    
    
    public interface ILevelRepository
    {
        
        
        
        UniTask<IReadOnlyList<LevelId>> GetAllLevelIdsAsync();
        
        
        
        
        UniTask<Level> GetByIdAsync(LevelId levelId);
        
        
        
        
        UniTask<Level> GetByIndexAsync(int index);
        
        
        
        
        UniTask<bool> ExistsAsync(LevelId levelId);
        
        
        
        
        UniTask<int> GetCountAsync();
    }
}

