using CleanArchtecture_Todo.Domain.Common;
using CleanArchtecture_Todo.Domain.Common.Interfaces;
using CleanArchtecture_Todo.Domain.Entities;

namespace CleanArchtecture_Todo.Domain.Events
{
    public class TodoCreatedDomainEvent : IDomainEvent
    {
        public DateTime OccurredOn => DateTime.UtcNow;
        public Guid EventId { get; } = Guid.NewGuid();
        public string EventType => nameof(TodoCreatedDomainEvent);
        public Todo Todo { get; }

        public TodoCreatedDomainEvent(Todo todo)
        {
            Todo = todo ?? throw new ArgumentNullException(nameof(todo));
        }
    }
}