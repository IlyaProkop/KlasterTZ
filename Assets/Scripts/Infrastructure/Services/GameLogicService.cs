using System.Collections.Generic;
using System.Linq;
using Domain.Entities;
using Domain.Services;
using Domain.Infrastructure;

namespace Infrastructure.Services
{
    public class GameLogicService : IGameLogicService
    {
        private readonly ILogger _logger;
        
        public GameLogicService(ILogger logger)
        {
            _logger = logger;
        }
        
        public bool ValidateSolution(Level level, IReadOnlyList<string> proposedOrder)
        {
            if (level == null || proposedOrder == null)
            {
                _logger.Warning("Invalid parameters for solution validation");
                return false;
            }
            
            try
            {
                return level.IsValidSolution(proposedOrder);
            }
            catch (System.Exception ex)
            {
                _logger.Error($"Error validating solution for level {level.Id}", ex);
                return false;
            }
        }
        
        public int CalculateScore(Level level, IReadOnlyList<string> solution, float timeSpent)
        {
            if (level == null || solution == null || timeSpent < 0)
            {
                _logger.Warning("Invalid parameters for score calculation");
                return 0;
            }
            
            try
            {
                int baseScore = 1000;
                float timeBonus = System.Math.Max(0, 500 - (timeSpent * 10));
                int complexityBonus = level.Words.Count * 50;
                
                int totalScore = (int)(baseScore + timeBonus + complexityBonus);
                
                _logger.Debug($"Calculated score for level {level.Id}: {totalScore} (base: {baseScore}, time: {timeBonus}, complexity: {complexityBonus})");
                
                return totalScore;
            }
            catch (System.Exception ex)
            {
                _logger.Error($"Error calculating score for level {level.Id}", ex);
                return 0;
            }
        }
        
        public bool CanUnlockNextLevel(IReadOnlyList<LevelId> completedLevels, int currentLevelIndex)
        {
            if (completedLevels == null)
            {
                _logger.Warning("Completed levels list is null");
                return false;
            }
            
            return currentLevelIndex < completedLevels.Count;
        }
        
        public string GetHint(Level level, IReadOnlyList<string> currentOrder)
        {
            if (level == null)
            {
                _logger.Warning("Level is null for hint generation");
                return "Подсказка недоступна";
            }
            
            try
            {
                
                if (level.Words.Any())
                {
                    var firstWord = level.Words.First().Value;
                    return $"Попробуйте начать с слова: {firstWord}";
                }
                
                return "Расположите слова в правильном порядке согласно кластерам";
            }
            catch (System.Exception ex)
            {
                _logger.Error($"Error generating hint for level {level.Id}", ex);
                return "Подсказка недоступна";
            }
        }
    }
}

