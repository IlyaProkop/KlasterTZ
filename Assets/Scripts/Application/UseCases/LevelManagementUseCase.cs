using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using Application.DTOs;
using Application.Queries;
using Domain.Entities;
using Domain.Repositories;
using Domain.Services;

namespace Application.UseCases
{   
    public class LevelManagementUseCase
    {
        private readonly ILevelRepository _levelRepository;
        private readonly IProgressService _progressService;
        
        public LevelManagementUseCase(ILevelRepository levelRepository, IProgressService progressService)
        {
            _levelRepository = levelRepository;
            _progressService = progressService;
        }
        public async UniTask<List<LevelDto>> GetAllLevelsAsync()
        {
            var levelIds = await _levelRepository.GetAllLevelIdsAsync();
            var levels = new List<LevelDto>();
            
            for (int i = 0; i < levelIds.Count; i++)
            {
                var level = await _levelRepository.GetByIdAsync(levelIds[i]);
                var dto = MapToDto(level, i);
                dto.IsCompleted = _progressService.IsLevelCompleted(level.Id);
                levels.Add(dto);
            }
            
            return levels;
        }
        public async UniTask<LevelDto> GetLevelAsync(GetLevelQuery query)
        {
            Level level;
            int index = 0;
            
            if (!string.IsNullOrEmpty(query.LevelId))
            {
                level = await _levelRepository.GetByIdAsync(new LevelId(query.LevelId));
                var allIds = await _levelRepository.GetAllLevelIdsAsync();
                index = allIds.ToList().FindIndex(id => id.Value == query.LevelId);
            }
            else if (query.LevelIndex.HasValue)
            {
                level = await _levelRepository.GetByIndexAsync(query.LevelIndex.Value);
                index = query.LevelIndex.Value;
            }
            else
            {
                throw new System.ArgumentException("Either LevelId or LevelIndex must be specified");
            }
            
            var dto = MapToDto(level, index);
            dto.IsCompleted = _progressService.IsLevelCompleted(level.Id);
            
            return dto;
        }
        public async UniTask<LevelDto> GetNextPlayableLevelAsync()
        {
            var levelIds = await _levelRepository.GetAllLevelIdsAsync();
            var nextIndex = _progressService.GetLastUnfinishedLevelIndex(levelIds);
            if (nextIndex < 0)
            {
                
                _progressService.ClearProgress();
                nextIndex = 0;
            }
            return await GetLevelAsync(new GetLevelQuery(nextIndex));
        }
        public async UniTask<bool> LevelExistsAsync(string levelId)
        {
            return await _levelRepository.ExistsAsync(new LevelId(levelId));
        }
        
        private LevelDto MapToDto(Level level, int index)
        {
            return new LevelDto
            {
                Id = level.Id.Value,
                WordLength = level.WordLength.Value,
                Words = level.Words.Select(w => w.Value).ToList(),
                Clusters = level.Clusters.Select(c => c.Value).ToList(),
                Index = index
            };
        }
    }
}

