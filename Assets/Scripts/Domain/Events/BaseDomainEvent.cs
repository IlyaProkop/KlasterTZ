using System;

namespace Domain.Events
{
    
    
    
    public abstract class BaseDomainEvent : IDomainEvent
    {
        public DateTime OccurredAt { get; }
        public string EventId { get; }
        
        protected BaseDomainEvent()
        {
            OccurredAt = DateTime.UtcNow;
            EventId = Guid.NewGuid().ToString();
        }
    }
}

