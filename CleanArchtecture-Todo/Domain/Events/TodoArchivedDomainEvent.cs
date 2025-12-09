using CleanArchtecture_Todo.Domain.Common;
using CleanArchtecture_Todo.Domain.Entities;

namespace CleanArchtecture_Todo.Domain.Events
{
    public class TodoArchivedDomainEvent: BaseDomainEvent
    {
        /// <summary>
        /// 归档的待办事项标识
        /// </summary>
        public Guid TodoId { get; }

        /// <summary>
        /// 待办事项标题
        /// </summary>
        public string Title { get; }

        /// <summary>
        /// 待办事项所有者标识
        /// </summary>
        public string OwnerId { get; }

        /// <summary>
        /// 执行归档的用户标识
        /// </summary>
        public string ArchivedByUserId { get; }

        /// <summary>
        /// 归档时间
        /// </summary>
        public DateTime ArchivedAt { get; }

        /// <summary>
        /// 归档前的完成状态
        /// </summary>
        public bool WasCompleted { get; }

        public TodoArchivedDomainEvent(Todo todo)
        {
            if (todo == null)
                throw new ArgumentNullException(nameof(todo));

            TodoId = todo.Id;
            Title = todo.Title;
            OwnerId = todo.OwnerId;
            ArchivedByUserId = todo.ArchivedByUserId ?? string.Empty;
            ArchivedAt = todo.ArchivedAt ?? DateTime.UtcNow;
            WasCompleted = todo.Status == Enums.TodoStatus.Completed;
        }
    }
}
