using CleanArchtecture_Todo.Domain.Common.Interfaces;
using CleanArchtecture_Todo.Domain.Entities;

namespace CleanArchtecture_Todo.Domain.Events
{
    public class CommentAddedDomainEvent : IDomainEvent
    {
        public DateTime OccurredOn => DateTime.UtcNow;
        public Guid EventId { get; } = Guid.NewGuid();
        public string EventType => nameof(CommentAddedDomainEvent);
        public Todo Todo { get; }
        public TodoComment Comment { get; }

        public CommentAddedDomainEvent(Todo todo, TodoComment comment)
        {
            Todo = todo ?? throw new ArgumentNullException(nameof(todo));
            Comment = comment ?? throw new ArgumentNullException(nameof(comment));
        }
    }
}