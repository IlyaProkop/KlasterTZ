using System;

namespace Domain.Events
{
    
    
    
    public interface IDomainEvent
    {
        
        
        
        DateTime OccurredAt { get; }
        
        
        
        
        string EventId { get; }
    }
}

