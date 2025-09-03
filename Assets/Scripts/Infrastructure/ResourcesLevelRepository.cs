using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Domain.Entities;
using Domain.Repositories;
using Domain.Infrastructure;
using Domain.Adapters;
using Infrastructure.Constants;
using ILogger = Domain.Infrastructure.ILogger;

namespace Infrastructure.Repositories
{
    
    
    
    public class ResourcesLevelRepository : ILevelRepository
    {

        private IReadOnlyList<LevelId> _cachedIds;
        private readonly ILogger _logger;
        private readonly Dictionary<string, TextAsset> _cacheById = new Dictionary<string, TextAsset>();

        public ResourcesLevelRepository(ILogger logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public UniTask<IReadOnlyList<LevelId>> GetAllLevelIdsAsync()
        {
            if (_cachedIds != null) return UniTask.FromResult(_cachedIds);
            
            try
            {
                var assets = UnityEngine.Resources.LoadAll<TextAsset>(ResourcePaths.LEVELS_FOLDER);
                
                var validAssets = new List<TextAsset>(assets.Length);
                for (int i = 0; i < assets.Length; i++)
                {
                    if (assets[i] != null)
                        validAssets.Add(assets[i]);
                }
                
                var ids = new List<LevelId>(validAssets.Count);
                for (int i = 0; i < validAssets.Count; i++)
                {
                    ids.Add(new LevelId(validAssets[i].name));
                }
                
                ids.Sort((a, b) => StringComparer.Ordinal.Compare(a.Value, b.Value));
                
                _cachedIds = ids.AsReadOnly();
                _logger.Info($"Loaded {ids.Count} level IDs from Resources");
                return UniTask.FromResult(_cachedIds);
            }
            catch (Exception ex)
            {
                _logger.Error("Failed to load level IDs from Resources", ex);
                return UniTask.FromResult<IReadOnlyList<LevelId>>(new List<LevelId>().AsReadOnly());
            }
        }

        public UniTask<Level> GetByIdAsync(LevelId levelId)
        {
            if (levelId.IsEmpty)
            {
                _logger.Warning("Attempted to load level with null ID");
                return UniTask.FromResult<Level>(null);
            }
            
            
            if (_cacheById.TryGetValue(levelId.Value, out var cached))
            {
                try
                {
                    var data = JsonUtility.FromJson<LevelResourceData>(cached.text);
                    data.Normalize();
                    return UniTask.FromResult(LevelDataAdapter.FromResourceData(data, resourceId: cached.name));
                }
                catch (Exception ex)
                {
                    _logger.Error($"Failed to parse cached level data for {levelId}", ex);
                }
            }

            
            var textAsset = UnityEngine.Resources.Load<TextAsset>($"{ResourcePaths.LEVELS_FOLDER}/{levelId.Value}");
            if (textAsset == null)
            {
                _logger.Error($"Level not found in Resources: {levelId}");
                return UniTask.FromResult<Level>(null);
            }
            
            try
            {
                var data = JsonUtility.FromJson<LevelResourceData>(textAsset.text);
                data.Normalize();
                _cacheById[levelId.Value] = textAsset;
                
                var level = LevelDataAdapter.FromResourceData(data, resourceId: textAsset.name);
                _logger.Debug($"Successfully loaded level: {levelId}");
                return UniTask.FromResult(level);
            }
            catch (Exception ex)
            {
                _logger.Error($"Failed to parse level data for {levelId}", ex);
                return UniTask.FromResult<Level>(null);
            }
        }

        public async UniTask<Level> GetByIndexAsync(int index)
        {
            var ids = await GetAllLevelIdsAsync();
            if (ids.Count == 0)
            {
                _logger.Warning("No levels available");
                return null;
            }
            
            if (index < 0) index = 0;
            if (index >= ids.Count) index = index % ids.Count;
            
            return await GetByIdAsync(ids[index]);
        }

        public async UniTask<bool> ExistsAsync(LevelId levelId)
        {
            if (levelId.IsEmpty) return false;
            
            var ids = await GetAllLevelIdsAsync();
            
            for (int i = 0; i < ids.Count; i++)
            {
                if (ids[i].Equals(levelId))
                    return true;
            }
            return false;
        }

        public async UniTask<int> GetCountAsync()
        {
            var ids = await GetAllLevelIdsAsync();
            return ids.Count;
        }
    }
}



