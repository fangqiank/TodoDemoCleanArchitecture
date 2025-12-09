using CleanArchtecture_Todo.Domain.Common.Interfaces;
using CleanArchtecture_Todo.Domain.Entities;

namespace CleanArchtecture_Todo.Domain.Events
{
    public class TodoItemAddedDomainEvent : IDomainEvent
    {
        public DateTime OccurredOn => DateTime.UtcNow;
        public Guid EventId { get; } = Guid.NewGuid();
        public string EventType => nameof(TodoItemAddedDomainEvent);
        public Todo Todo { get; }
        public TodoItem TodoItem { get; }

        public TodoItemAddedDomainEvent(Todo todo, TodoItem todoItem)
        {
            Todo = todo ?? throw new ArgumentNullException(nameof(todo));
            TodoItem = todoItem ?? throw new ArgumentNullException(nameof(todoItem));
        }
    }
}