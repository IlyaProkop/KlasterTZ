using System;
using System.Collections.Generic;
using Domain.Events;

namespace Infrastructure.Events
{
    
    
    
    
    public static class GameEvents
    {
        private static IDomainEventPublisher _eventPublisher;
        
        
        
        
        public static void Initialize(IDomainEventPublisher eventPublisher)
        {
            _eventPublisher = eventPublisher ?? throw new ArgumentNullException(nameof(eventPublisher));
        }
        
        public static event Action<LevelCompletedEvent> OnLevelCompleted;
        public static event Action<BoardChangedEvent> OnBoardChanged;
        public static event Action<LevelLoadedEvent> OnLevelLoaded;
        public static event Action<GameStartedEvent> OnGameStarted;
        public static event Action<ProgressUpdatedEvent> OnProgressUpdated;
        
        public static void LevelCompleted(string levelId, List<string> solution, float timeSpent)
        {
            var legacyEvent = new LevelCompletedEvent(levelId, solution, timeSpent);
            OnLevelCompleted?.Invoke(legacyEvent);
            
            
            if (_eventPublisher != null)
            {
                var domainEvent = new LevelCompletedDomainEvent(levelId, solution, timeSpent);
                _eventPublisher.Publish(domainEvent);
            }
        }
        
        public static void BoardChanged(List<List<string>> currentBoard)
        {
            var legacyEvent = new BoardChangedEvent(currentBoard);
            OnBoardChanged?.Invoke(legacyEvent);
            
            
            if (_eventPublisher != null)
            {
                var domainEvent = new BoardChangedDomainEvent(currentBoard);
                _eventPublisher.Publish(domainEvent);
            }
        }
        
        public static void LevelLoaded(string levelId, IReadOnlyList<string> clusters)
        {
            var legacyEvent = new LevelLoadedEvent(levelId, clusters);
            OnLevelLoaded?.Invoke(legacyEvent);
            
            
            if (_eventPublisher != null)
            {
                var domainEvent = new LevelLoadedDomainEvent(levelId, clusters);
                _eventPublisher.Publish(domainEvent);
            }
        }
        
        public static void GameStarted(string levelId)
        {
            var legacyEvent = new GameStartedEvent(levelId);
            OnGameStarted?.Invoke(legacyEvent);
            
            
            if (_eventPublisher != null)
            {
                var domainEvent = new GameStartedDomainEvent(levelId);
                _eventPublisher.Publish(domainEvent);
            }
        }
        
        public static void ProgressUpdated(int completedLevels, int totalLevels)
        {
            var legacyEvent = new ProgressUpdatedEvent(completedLevels, totalLevels);
            OnProgressUpdated?.Invoke(legacyEvent);
            
            
            if (_eventPublisher != null)
            {
                var domainEvent = new ProgressUpdatedDomainEvent(completedLevels, totalLevels);
                _eventPublisher.Publish(domainEvent);
            }
        }
    }
    
    public readonly struct LevelCompletedEvent
    {
        public readonly string LevelId;
        public readonly List<string> Solution;
        public readonly float TimeSpent;
        
        public LevelCompletedEvent(string levelId, List<string> solution, float timeSpent)
        {
            LevelId = levelId;
            Solution = solution;
            TimeSpent = timeSpent;
        }
    }
    
    public readonly struct BoardChangedEvent
    {
        public readonly List<List<string>> CurrentBoard;
        
        public BoardChangedEvent(List<List<string>> currentBoard)
        {
            CurrentBoard = currentBoard;
        }
    }
    
    public readonly struct LevelLoadedEvent
    {
        public readonly string LevelId;
        public readonly IReadOnlyList<string> Clusters;
        
        public LevelLoadedEvent(string levelId, IReadOnlyList<string> clusters)
        {
            LevelId = levelId;
            Clusters = clusters;
        }
    }
    
    public readonly struct GameStartedEvent
    {
        public readonly string LevelId;
        
        public GameStartedEvent(string levelId)
        {
            LevelId = levelId;
        }
    }
    
    public readonly struct ProgressUpdatedEvent
    {
        public readonly int CompletedLevels;
        public readonly int TotalLevels;
        
        public ProgressUpdatedEvent(int completedLevels, int totalLevels)
        {
            CompletedLevels = completedLevels;
            TotalLevels = totalLevels;
        }
    }
}

