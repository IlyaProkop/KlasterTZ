using System.Linq;
using Cysharp.Threading.Tasks;
using Application.DTOs;
using Application.Queries;
using Domain.Entities;
using Domain.Repositories;
using Domain.Services;

namespace Application.UseCases
{
    public class ProgressManagementUseCase
    {
        private readonly IProgressService _progressService;
        private readonly ILevelRepository _levelRepository;
        
        public ProgressManagementUseCase(IProgressService progressService, ILevelRepository levelRepository)
        {
            _progressService = progressService;
            _levelRepository = levelRepository;
        }
        public async UniTask<ProgressDto> GetProgressAsync(GetProgressQuery query)
        {
            var completedCount = _progressService.GetCompletedLevelsCount();
            var totalCount = await _levelRepository.GetCountAsync();
            
            var dto = new ProgressDto
            {
                CompletedLevelsCount = completedCount,
                LastLevelIndex = GetLastLevelIndex(),
                NextLevelIndex = GetNextLevelIndex(totalCount)
            };
            
            if (query.IncludeCompletedLevels)
            {
                dto.CompletedLevelIds = _progressService.GetCompletedLevels()
                    .Select(id => id.Value)
                    .ToList();
            }
            
            if (query.CalculatePercentage && totalCount > 0)
            {
                dto.CompletionPercentage = (float)completedCount / totalCount * 100f;
            }
            
            return dto;
        }
        public async UniTask<int> GetNextPlayableLevelIndexAsync()
        {
            var levelIds = await _levelRepository.GetAllLevelIdsAsync();
            var index = _progressService.GetLastUnfinishedLevelIndex(levelIds);
            if (index < 0)
            {
                _progressService.ClearProgress();
                return 0;
            }
            return index;
        }
        public bool IsLevelCompleted(string levelId)
        {
            return _progressService.IsLevelCompleted(new LevelId(levelId));
        }
        public string GetLastSolvedOrder()
        {
            return _progressService.GetLastSolvedOrder();
        }
        public void SetLastSolvedOrder(string order)
        {
            _progressService.SetLastSolvedOrder(order);
        }
        
        private int GetLastLevelIndex()
        {            
            return 0; 
        }
        
        private int GetNextLevelIndex(int totalCount)
        {
            return _progressService.GetNextLevelIndex(totalCount);
        }
    }
}
