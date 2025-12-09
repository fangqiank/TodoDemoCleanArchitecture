using CleanArchtecture_Todo.Domain.Common.Interfaces;
using CleanArchtecture_Todo.Domain.Entities;

namespace CleanArchtecture_Todo.Domain.Events
{
    public class TodoItemRemovedDomainEvent : IDomainEvent
    {
        public DateTime OccurredOn => DateTime.UtcNow;
        public Guid EventId { get; } = Guid.NewGuid();
        public string EventType => nameof(TodoItemRemovedDomainEvent);
        public Todo Todo { get; }
        public TodoItem TodoItem { get; }

        public TodoItemRemovedDomainEvent(Todo todo, TodoItem todoItem)
        {
            Todo = todo ?? throw new ArgumentNullException(nameof(todo));
            TodoItem = todoItem ?? throw new ArgumentNullException(nameof(todoItem));
        }
    }
}