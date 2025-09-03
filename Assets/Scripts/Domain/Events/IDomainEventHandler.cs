using Cysharp.Threading.Tasks;

namespace Domain.Events
{
    
    
    
    public interface IDomainEventHandler<in T> where T : IDomainEvent
    {
        
        
        
        UniTask HandleAsync(T domainEvent);
    }
}

