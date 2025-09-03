using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using Application.UseCases;
using Application.DTOs;
using Application.Queries;
using Domain.Entities;
using Domain.Services;
using Domain.Infrastructure;
using Presentation.Abstractions;
using Modules.WordClusters.Gameplay;
using VContainer;

namespace Modules.WordClusters.Presentation
{
    public class GamePresenter
    {
        private const int DefaultRows = 4;

        [Inject] private LevelManagementUseCase _useCases;
        [Inject] private IGameplayValidator _validator;
        [Inject] private ISceneNavigator _navigator;

        private GameView _view;
        private LevelDto _level;
        private int _levelIndex;
        private List<string> _levelIds;
        private readonly List<string> _solvedOrder = new List<string>();
        private readonly HashSet<string> _solvedSeen = new HashSet<string>();
        private bool _completedFired;
        [Inject] private IProgressService _progress;
        [Inject] private ILogger _logger;

        public async UniTask InitializeAsync(GameView view)
        {
            _view = view;
            _view.BoardChanged += ValidateBoard;
            _view.BuildUi();
            await LoadLevelAsync();
            _view.BuildBoard(DefaultRows);
            _view.BuildClusters(_level.Clusters);
        }

        private async UniTask LoadLevelAsync()
        {
            var levels = await _useCases.GetAllLevelsAsync();
            
            _levelIds = new List<string>(levels.Count);
            var levelIdObjects = new List<LevelId>(levels.Count);
            
            foreach (var level in levels)
            {
                _levelIds.Add(level.Id);
                levelIdObjects.Add(new LevelId(level.Id));
            }
            
            var sceneIndex = _navigator.GetSceneParameter<int>("LevelIndex", -1);
            _levelIndex = sceneIndex >= 0 ? sceneIndex : _progress.GetLastUnfinishedLevelIndex(levelIdObjects);
            if (_levelIndex < 0 && _levelIds.Count > 0) _levelIndex = 0; 
            _level = await _useCases.GetLevelAsync(new GetLevelQuery(_levelIndex));
            
            _view.UpdateDebug($"Level: {_level.Id}  Clusters: {_level.Clusters.Count}  Words: {_level.Words.Count}");            
        }

        private void ValidateBoard()
        {
            int valid;
            var rowsSeq = _view.GetRowsSequences();
            var ok = _validator.Validate(_level.Words, rowsSeq, _view.TotalClusters, out valid);
            UpdateSolved(rowsSeq);
            _view.UpdateDebug($"Level: {_level.Id}  Placed: {CountPlaced(rowsSeq)}/{_view.TotalClusters}  ValidWordsNow: {valid}/{_level.Words.Count}");
            if (ok) _ = OnLevelCompleted();
        }

        private void UpdateSolved(System.Collections.Generic.List<System.Collections.Generic.List<string>> rows)
        {           
            var target = new System.Collections.Generic.HashSet<string>(_level.Words);
            foreach (var seq in rows)
            {
                var concat = string.Concat(seq);
                if (!string.IsNullOrEmpty(concat) && target.Contains(concat))
                {
                    if (_solvedSeen.Add(concat))
                    {
                        _solvedOrder.Add(concat);
                    }
                }
            }
        }

        private static int CountPlaced(List<List<string>> rows)
        {
            int c = 0; foreach (var r in rows) c += r.Count; return c;
        }

        private async UniTask OnLevelCompleted()
        {
            if (_completedFired) return;
            _completedFired = true;

            if (_levelIds == null)
            {
                var levels = await _useCases.GetAllLevelsAsync();
                _levelIds = levels.Select(l => l.Id).ToList();
            }
            
            _progress.MarkLevelCompleted(new LevelId(_level.Id), _levelIndex);

            var joined = string.Join("|", _solvedOrder);
            _progress.SetLastSolvedOrder(joined);
            _progress.SetLastLevelIndex((_levelIndex + 1) % _levelIds.Count);

            await _navigator.LoadVictoryAsync();
        }
    }
}



