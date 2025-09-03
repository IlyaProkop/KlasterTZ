using Cysharp.Threading.Tasks;

namespace Domain.Events
{
    
    
    
    public interface IDomainEventPublisher
    {
        
        
        
        UniTask PublishAsync<T>(T domainEvent) where T : IDomainEvent;
        
        
        
        
        void Publish<T>(T domainEvent) where T : IDomainEvent;
    }
}

