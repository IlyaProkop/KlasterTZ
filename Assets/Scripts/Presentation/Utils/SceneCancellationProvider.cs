using System;
using System.Threading;
using VContainer.Unity;
using Cysharp.Threading.Tasks;
using Domain.Infrastructure;

namespace Presentation.Utils
{
    
    
    
    public sealed class SceneCancellationProvider : ISceneCancellation, IAsyncStartable, IDisposable
    {
        private CancellationTokenSource _cancellationTokenSource;
        private readonly ILogger _logger;
        
        public CancellationToken Token => _cancellationTokenSource?.Token ?? CancellationToken.None;

        public SceneCancellationProvider(ILogger logger = null)
        {
            _logger = logger;
            _cancellationTokenSource = new CancellationTokenSource();
        }

        public async UniTask StartAsync(CancellationToken cancellation)
        {
            try
            {
                
                _cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellation);
                _logger?.Debug("SceneCancellationProvider started");
                await UniTask.CompletedTask;
            }
            catch (Exception ex)
            {
                _logger?.Error("Failed to start SceneCancellationProvider", ex);
                throw;
            }
        }
        
        public CancellationToken CreateChildToken()
        {
            try
            {
                var childSource = CancellationTokenSource.CreateLinkedTokenSource(Token);
                return childSource.Token;
            }
            catch (Exception ex)
            {
                _logger?.Error("Failed to create child cancellation token", ex);
                return CancellationToken.None;
            }
        }
        
        public void Cancel()
        {
            try
            {
                _cancellationTokenSource?.Cancel();
                _logger?.Info("Scene operations cancelled");
            }
            catch (Exception ex)
            {
                _logger?.Error("Failed to cancel scene operations", ex);
            }
        }
        
        public void Dispose()
        {
            try
            {
                _cancellationTokenSource?.Dispose();
                _cancellationTokenSource = null;
                _logger?.Debug("SceneCancellationProvider disposed");
            }
            catch (Exception ex)
            {
                _logger?.Error("Failed to dispose SceneCancellationProvider", ex);
            }
        }
    }
}



