using System;
using Cysharp.Threading.Tasks;
using Domain.Infrastructure;
using UnityEngine;
using ILogger = Domain.Infrastructure.ILogger;

namespace Infrastructure.ProgressStores
{
    public class PlayerPrefsProgressStore : IProgressStore
    {
        private readonly string _key;
        private readonly ILogger _logger;

        public PlayerPrefsProgressStore(string key = "KlasterTZ_Progress_v4", ILogger logger = null)
        {
            _key = key ?? throw new ArgumentNullException(nameof(key));
            _logger = logger;
        }

        public UniTask<string> LoadAsync()
        {
            try
            {
                var data = PlayerPrefs.GetString(_key, string.Empty);
                _logger?.Debug($"Loaded progress from PlayerPrefs, length: {data.Length}");
                return UniTask.FromResult(data);
            }
            catch (Exception ex)
            {
                _logger?.Error("Failed to load progress from PlayerPrefs", ex);
                return UniTask.FromResult(string.Empty);
            }
        }

        public UniTask SaveAsync(string data)
        {
            try
            {
                PlayerPrefs.SetString(_key, data ?? string.Empty);
                PlayerPrefs.Save();
                _logger?.Debug($"Saved progress to PlayerPrefs, length: {(data?.Length ?? 0)}");
                return UniTask.CompletedTask;
            }
            catch (Exception ex)
            {
                _logger?.Error("Failed to save progress to PlayerPrefs", ex);
                return UniTask.CompletedTask;
            }
        }
        
        public UniTask<bool> ExistsAsync()
        {
            try
            {
                var exists = PlayerPrefs.HasKey(_key);
                return UniTask.FromResult(exists);
            }
            catch (Exception ex)
            {
                _logger?.Error("Failed to check progress existence in PlayerPrefs", ex);
                return UniTask.FromResult(false);
            }
        }
        
        public UniTask ClearAsync()
        {
            try
            {
                PlayerPrefs.DeleteKey(_key);
                PlayerPrefs.Save();
                _logger?.Info("Cleared progress from PlayerPrefs");
                return UniTask.CompletedTask;
            }
            catch (Exception ex)
            {
                _logger?.Error("Failed to clear progress from PlayerPrefs", ex);
                return UniTask.CompletedTask;
            }
        }
    }
}


