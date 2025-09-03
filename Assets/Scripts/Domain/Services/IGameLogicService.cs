using System.Collections.Generic;
using Domain.Entities;

namespace Domain.Services
{
    
    
    
    public interface IGameLogicService
    {
        
        
        
        bool ValidateSolution(Level level, IReadOnlyList<string> proposedOrder);
        
        
        
        
        int CalculateScore(Level level, IReadOnlyList<string> solution, float timeSpent);
        
        
        
        
        bool CanUnlockNextLevel(IReadOnlyList<LevelId> completedLevels, int currentLevelIndex);
        
        
        
        
        string GetHint(Level level, IReadOnlyList<string> currentOrder);
    }
}

