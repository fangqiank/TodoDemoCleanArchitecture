using CleanArchtecture_Todo.Domain.Common.Interfaces;
using CleanArchtecture_Todo.Domain.Entities;

namespace CleanArchtecture_Todo.Domain.Events
{
    public class TodoUnarchivedDomainEvent : IDomainEvent
    {
        public DateTime OccurredOn => DateTime.UtcNow;
        public Guid EventId { get; } = Guid.NewGuid();
        public string EventType => nameof(TodoUnarchivedDomainEvent);
        public Todo Todo { get; }

        public TodoUnarchivedDomainEvent(Todo todo)
        {
            Todo = todo ?? throw new ArgumentNullException(nameof(todo));
        }
    }
}