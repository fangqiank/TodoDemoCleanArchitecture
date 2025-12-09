using CleanArchtecture_Todo.Domain.Common.Interfaces;

namespace CleanArchtecture_Todo.Domain.Common
{
    public class BaseDomainEvent : IDomainEvent
    {
        public DateTime OccurredOn { get; protected set; } = DateTime.UtcNow;

        public Guid EventId { get; protected set; } = Guid.NewGuid();

        public string EventType => GetType().Name;
        public int Version { get; protected set; } = 1;
        public Guid? AggregateId { get; protected set; }
        public string? TriggeredBy { get; protected set; }
        public Dictionary<string, object> Metadata { get; protected set; } = new();
    }
}
