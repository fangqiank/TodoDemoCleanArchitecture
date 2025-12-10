using CleanArchtecture_Todo.Domain.Common;
using CleanArchtecture_Todo.Domain.ValueObjects;

namespace CleanArchtecture_Todo.Domain.Entities
{
    public class TodoAttachment : BaseEntity
    {
        public string FileName { get; private set; } = null!;
        public string FilePath { get; private set; } = null!;
        public string ContentType { get; private set; } = null!;
        public long FileSize { get; private set; }
        public string UserId { get; private set; } = null!;
        public Guid TodoId { get; private set; }
        public Todo Todo { get; private set; } = null!;

        private TodoAttachment() { }

        public TodoAttachment(Todo todo, string fileName, string filePath, string contentType, long fileSize, string userId)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                throw new DomainException("文件名不能为空");

            if (string.IsNullOrWhiteSpace(filePath))
                throw new DomainException("文件路径不能为空");

            if (string.IsNullOrWhiteSpace(userId))
                throw new DomainException("用户ID不能为空");

            if (fileSize <= 0)
                throw new DomainException("文件大小必须大于0");

            Todo = todo ?? throw new ArgumentNullException(nameof(todo));
            TodoId = todo.Id;
            FileName = fileName.Trim();
            FilePath = filePath.Trim();
            ContentType = contentType ?? throw new ArgumentNullException(nameof(contentType));
            FileSize = fileSize;
            UserId = userId;
        }

        public static TodoAttachment Create(Todo todo, string fileName, string filePath, string contentType, long fileSize, string userId)
        {
            return new TodoAttachment(todo, fileName, filePath, contentType, fileSize, userId);
        }
    }
}