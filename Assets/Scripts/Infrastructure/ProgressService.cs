using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Domain.Entities;
using Domain.Services;
using Domain.Infrastructure;
using ILogger = Domain.Infrastructure.ILogger;

namespace Infrastructure.Services
{
    [Serializable]
    public class ProgressState
    {
        public List<string> completedLevelIds = new List<string>();
        public int lastLevelIndex = 0;
        public string lastSolvedOrder = string.Empty;
    }

    public class ProgressService : IProgressService
    {
        private ProgressState _state;
        private readonly ILogger _logger;
        private readonly IProgressStore _store;

        public ProgressService(ILogger logger, IProgressStore store)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _store = store ?? throw new ArgumentNullException(nameof(store));
            _ = LoadAsync();
        }

        private async UniTask LoadAsync()
        {
            try
            {
                var json = await _store.LoadAsync();
                if (string.IsNullOrEmpty(json))
                {
                    _state = new ProgressState();
                    _logger.Info("Created new progress state");
                    return;
                }
                
                _state = JsonUtility.FromJson<ProgressState>(json) ?? new ProgressState();
                _logger.Info($"Loaded progress: {_state.completedLevelIds.Count} completed levels");
            }
            catch (Exception ex)
            {
                _state = new ProgressState();
                _logger.Error("Failed to load progress, created new state", ex);
            }
        }

        private async UniTask SaveAsync()
        {
            try
            {
                var json = JsonUtility.ToJson(_state);
                await _store.SaveAsync(json);
                _logger.Debug("Progress saved successfully");
            }
            catch (Exception ex)
            {
                _logger.Error("Failed to save progress", ex);
            }
        }

        public int GetCompletedLevelsCount() => _state?.completedLevelIds?.Count ?? 0;
        
        public bool IsLevelCompleted(LevelId levelId)
        {
            if (levelId.IsEmpty || _state?.completedLevelIds == null) return false;
            return _state.completedLevelIds.Contains(levelId.Value);
        }
        
        public void MarkLevelCompleted(LevelId levelId, int levelIndex)
        {
            if (levelId.IsEmpty) return;
            
            if (_state.completedLevelIds == null)
                _state.completedLevelIds = new List<string>();
                
            if (!_state.completedLevelIds.Contains(levelId.Value))
            {
                _state.completedLevelIds.Add(levelId.Value);
                _logger.Info($"Level completed: {levelId}");
            }
            
            _state.lastLevelIndex = levelIndex;
            _ = SaveAsync(); 
        }
        
        public int GetLastUnfinishedLevelIndex(IReadOnlyList<LevelId> levelIds)
        {
            if (levelIds == null || levelIds.Count == 0) return 0;
            if (_state?.completedLevelIds == null) return 0;
            
            var completedSet = new HashSet<string>(_state.completedLevelIds);
            for (int i = 0; i < levelIds.Count; i++)
            {
                if (!completedSet.Contains(levelIds[i].Value))
                    return i;
            }
            
            return -1;
        }

        public int GetNextLevelIndex(int totalCount)
        {
            if (totalCount <= 0) return 0;
            var next = (_state.lastLevelIndex + 1) % totalCount;
            return next;
        }

        public void SetLastLevelIndex(int index)
        {
            if (index < 0) index = 0;
            _state.lastLevelIndex = index;
            _ = SaveAsync(); 
        }

        public string GetLastSolvedOrder()
        {
            return _state?.lastSolvedOrder ?? string.Empty;
        }

        public void SetLastSolvedOrder(string order)
        {
            if (_state == null) _state = new ProgressState();
            _state.lastSolvedOrder = order ?? string.Empty;
            _ = SaveAsync(); 
        }
        
        public IReadOnlyList<LevelId> GetCompletedLevels()
        {
            if (_state?.completedLevelIds == null) return new List<LevelId>().AsReadOnly();
            return _state.completedLevelIds.Select(id => new LevelId(id)).ToList().AsReadOnly();
        }

        public void ClearProgress()
        {
            _state = new ProgressState();
            _ = SaveAsync();
            _logger.Info("Progress cleared");
        }
    }
}



