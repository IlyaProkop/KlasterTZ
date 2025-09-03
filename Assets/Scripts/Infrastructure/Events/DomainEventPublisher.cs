using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using Domain.Events;
using Domain.Infrastructure;
using VContainer;

namespace Infrastructure.Events
{
    
    
    
    public class DomainEventPublisher : IDomainEventPublisher
    {
        private readonly IObjectResolver _resolver;
        private readonly ILogger _logger;
        
        public DomainEventPublisher(IObjectResolver resolver, ILogger logger)
        {
            _resolver = resolver ?? throw new ArgumentNullException(nameof(resolver));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }
        
        public async UniTask PublishAsync<T>(T domainEvent) where T : IDomainEvent
        {
            if (domainEvent == null)
                throw new ArgumentNullException(nameof(domainEvent));
                
            try
            {
                var handlers = _resolver.Resolve<IEnumerable<IDomainEventHandler<T>>>();
                
                if (handlers?.Any() == true)
                {
                    var tasks = handlers.Select(handler => handler.HandleAsync(domainEvent));
                    await UniTask.WhenAll(tasks);
                    
                    _logger.Info($"Published domain event: {typeof(T).Name}");
                }
                else
                {
                    _logger.Warning($"No handlers found for domain event: {typeof(T).Name}");
                }
            }
            catch (Exception ex)
            {
                _logger.Error($"Error publishing domain event: {typeof(T).Name}", ex);
                throw;
            }
        }
        
        public void Publish<T>(T domainEvent) where T : IDomainEvent
        {
            if (domainEvent == null)
                throw new ArgumentNullException(nameof(domainEvent));
                
            try
            {
                var handlers = _resolver.Resolve<IEnumerable<IDomainEventHandler<T>>>();
                
                if (handlers?.Any() == true)
                {
                    foreach (var handler in handlers)
                    {
                        
                        UniTask.Void(async () => await handler.HandleAsync(domainEvent));
                    }
                    
                    _logger.Info($"Published domain event: {typeof(T).Name}");
                }
                else
                {
                    _logger.Warning($"No handlers found for domain event: {typeof(T).Name}");
                }
            }
            catch (Exception ex)
            {
                _logger.Error($"Error publishing domain event: {typeof(T).Name}", ex);
                throw;
            }
        }
    }
}

