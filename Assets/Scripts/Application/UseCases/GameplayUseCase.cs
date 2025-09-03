using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Application.DTOs;
using Application.Commands;
using Domain.Entities;
using Domain.Repositories;
using Domain.Services;

namespace Application.UseCases
{    
    public class GameplayUseCase
    {
        private readonly ILevelRepository _levelRepository;
        private readonly IProgressService _progressService;
        private readonly IGameLogicService _gameLogicService;        
        public GameplayUseCase(
            ILevelRepository levelRepository, 
            IProgressService progressService,
            IGameLogicService gameLogicService)
        {
            _levelRepository = levelRepository;
            _progressService = progressService;
            _gameLogicService = gameLogicService;
        }               
        public async UniTask<bool> ValidateSolutionAsync(string levelId, List<string> solution)
        {
            var level = await _levelRepository.GetByIdAsync(new LevelId(levelId));
            return _gameLogicService.ValidateSolution(level, solution);
        }  
        public async UniTask<GameResultDto> CompleteLevelAsync(CompleteLevelCommand command)
        {
            var level = await _levelRepository.GetByIdAsync(new LevelId(command.LevelId));
            var isValidSolution = _gameLogicService.ValidateSolution(level, command.Solution);
            
            var result = new GameResultDto
            {
                LevelId = command.LevelId,
                IsSuccess = isValidSolution,
                TimeSpent = command.TimeSpent,
                Solution = command.Solution
            };
            
            if (isValidSolution)
            {               
                _progressService.MarkLevelCompleted(new LevelId(command.LevelId), command.LevelIndex);                
                
                _progressService.SetLastSolvedOrder(string.Join(",", command.Solution));                
                
                result.Score = _gameLogicService.CalculateScore(level, command.Solution, command.TimeSpent);
            }
            else
            {
                result.ErrorMessage = "Неправильное решение";
            }
            
            return result;
        }
        public async UniTask<string> GetHintAsync(string levelId, List<string> currentOrder)
        {
            var level = await _levelRepository.GetByIdAsync(new LevelId(levelId));
            return _gameLogicService.GetHint(level, currentOrder);
        }       
        
        public async UniTask<bool> CanUnlockNextLevelAsync(int currentLevelIndex)
        {
            var completedLevels = _progressService.GetCompletedLevels();
            return _gameLogicService.CanUnlockNextLevel(completedLevels, currentLevelIndex);
        }
    }
}
