using CleanArchtecture_Todo.Domain.Common;
using CleanArchtecture_Todo.Domain.ValueObjects;

namespace CleanArchtecture_Todo.Domain.Entities
{
    public class TodoComment : BaseEntity
    {
        public string Content { get; private set; } = null!;
        public string UserId { get; private set; } = null!;
        public string? AuthorName { get; private set; }
        public Guid TodoId { get; private set; }
        public Todo Todo { get; private set; } = null!;

        private TodoComment() { }

        public TodoComment(Todo todo, string content, string userId, string? authorName = null)
        {
            if (string.IsNullOrWhiteSpace(content))
                throw new DomainException("评论内容不能为空");

            if (string.IsNullOrWhiteSpace(userId))
                throw new DomainException("用户ID不能为空");

            Todo = todo ?? throw new ArgumentNullException(nameof(todo));
            TodoId = todo.Id;
            Content = content.Trim();
            UserId = userId;
            AuthorName = authorName;
        }

        public void UpdateContent(string newContent, string userId)
        {
            if (UserId != userId)
                throw new DomainException("只有评论作者可以修改评论");

            if (string.IsNullOrWhiteSpace(newContent))
                throw new DomainException("评论内容不能为空");

            Content = newContent.Trim();
            UpdateTimestamp();
        }
    }
}