using System.Collections.Generic;

namespace Domain.Events
{
    
    
    
    public class LevelCompletedDomainEvent : BaseDomainEvent
    {
        public string LevelId { get; }
        public IReadOnlyList<string> Solution { get; }
        public float TimeSpent { get; }
        
        public LevelCompletedDomainEvent(string levelId, IReadOnlyList<string> solution, float timeSpent)
        {
            LevelId = levelId;
            Solution = solution;
            TimeSpent = timeSpent;
        }
    }
    
    
    
    
    public class BoardChangedDomainEvent : BaseDomainEvent
    {
        public IReadOnlyList<IReadOnlyList<string>> CurrentBoard { get; }
        
        public BoardChangedDomainEvent(IReadOnlyList<IReadOnlyList<string>> currentBoard)
        {
            CurrentBoard = currentBoard;
        }
    }
    
    
    
    
    public class LevelLoadedDomainEvent : BaseDomainEvent
    {
        public string LevelId { get; }
        public IReadOnlyList<string> Clusters { get; }
        
        public LevelLoadedDomainEvent(string levelId, IReadOnlyList<string> clusters)
        {
            LevelId = levelId;
            Clusters = clusters;
        }
    }
    
    
    
    
    public class GameStartedDomainEvent : BaseDomainEvent
    {
        public string LevelId { get; }
        
        public GameStartedDomainEvent(string levelId)
        {
            LevelId = levelId;
        }
    }
    
    
    
    
    public class ProgressUpdatedDomainEvent : BaseDomainEvent
    {
        public int CompletedLevels { get; }
        public int TotalLevels { get; }
        
        public ProgressUpdatedDomainEvent(int completedLevels, int totalLevels)
        {
            CompletedLevels = completedLevels;
            TotalLevels = totalLevels;
        }
    }
}

