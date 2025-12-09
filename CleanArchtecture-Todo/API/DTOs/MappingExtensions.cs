using CleanArchtecture_Todo.Domain.Entities;

namespace CleanArchtecture_Todo.API.DTOs
{
    public static class MappingExtensions
    {
        public static TodoDto ToDto(this Todo todo)
        {
            return new TodoDto(
                todo.Id,
                todo.Title,
                todo.Description,
                todo.Status,
                todo.Priority,
                todo.DueDate,
                todo.OwnerId,
                todo.IsArchived,
                todo.ArchivedAt,
                todo.ArchivedByUserId,
                todo.CreatedAt,
                todo.UpdatedAt,
                todo.Items.Select(item => item.ToDto()).ToList(),
                todo.Comments.Select(comment => comment.ToDto()).ToList(),
                todo.Attachments.Select(attachment => attachment.ToDto()).ToList()
            );
        }

        public static TodoItemDto ToDto(this TodoItem todoItem)
        {
            return new TodoItemDto(
                todoItem.Id,
                todoItem.Description,
                todoItem.IsCompleted,
                todoItem.CreatedAt,
                todoItem.UpdatedAt
            );
        }

        public static TodoCommentDto ToDto(this TodoComment todoComment)
        {
            return new TodoCommentDto(
                todoComment.Id,
                todoComment.Content,
                todoComment.UserId,
                todoComment.AuthorName,
                todoComment.CreatedAt,
                todoComment.UpdatedAt
            );
        }

        public static TodoAttachmentDto ToDto(this TodoAttachment todoAttachment)
        {
            return new TodoAttachmentDto(
                todoAttachment.Id,
                todoAttachment.FileName,
                todoAttachment.FilePath,
                todoAttachment.ContentType,
                todoAttachment.FileSize,
                todoAttachment.UserId,
                todoAttachment.CreatedAt,
                todoAttachment.UpdatedAt
            );
        }
    }
}