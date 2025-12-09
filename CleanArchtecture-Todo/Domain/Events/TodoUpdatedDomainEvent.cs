using CleanArchtecture_Todo.Domain.Common.Interfaces;
using CleanArchtecture_Todo.Domain.Entities;

namespace CleanArchtecture_Todo.Domain.Events
{
    public class TodoUpdatedDomainEvent : IDomainEvent
    {
        public DateTime OccurredOn => DateTime.UtcNow;
        public Guid EventId { get; } = Guid.NewGuid();
        public string EventType => nameof(TodoUpdatedDomainEvent);
        public Todo Todo { get; }
        public string PropertyName { get; }
        public object NewValue { get; }

        public TodoUpdatedDomainEvent(Todo todo, string propertyName, object newValue)
        {
            Todo = todo ?? throw new ArgumentNullException(nameof(todo));
            PropertyName = propertyName ?? throw new ArgumentNullException(nameof(propertyName));
            NewValue = newValue ?? throw new ArgumentNullException(nameof(newValue));
        }
    }
}