using System.Collections.Generic;
using Domain.Entities;

namespace Domain.Services
{
    
    
    
    public interface IProgressService
    {
        
        
        
        int GetCompletedLevelsCount();
        
        
        
        
        bool IsLevelCompleted(LevelId levelId);
        
        
        
        
        void MarkLevelCompleted(LevelId levelId, int levelIndex);
        
        
        
        
        int GetLastUnfinishedLevelIndex(IReadOnlyList<LevelId> levelIds);
        
        
        
        
        string GetLastSolvedOrder();
        
        
        
        
        void SetLastSolvedOrder(string order);
        
        
        
        
        int GetNextLevelIndex(int totalCount);
        
        
        
        
        void SetLastLevelIndex(int index);
        
        
        
        
        IReadOnlyList<LevelId> GetCompletedLevels();

        
        
        
        void ClearProgress();
    }
}

