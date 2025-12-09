using CleanArchtecture_Todo.Domain.Enums;

namespace CleanArchtecture_Todo.API.DTOs
{
    public record TodoDto(
        Guid Id,
        string Title,
        string? Description,
        TodoStatus Status,
        PriorityLevel Priority,
        DateTime? DueDate,
        string OwnerId,
        bool IsArchived,
        DateTime? ArchivedAt,
        string? ArchivedByUserId,
        DateTime CreatedAt,
        DateTime UpdatedAt,
        List<TodoItemDto> Items,
        List<TodoCommentDto> Comments,
        List<TodoAttachmentDto> Attachments
    );

    public record TodoItemDto(
        Guid Id,
        string Description,
        bool IsCompleted,
        DateTime CreatedAt,
        DateTime UpdatedAt
    );

    public record TodoCommentDto(
        Guid Id,
        string Content,
        string UserId,
        string? AuthorName,
        DateTime CreatedAt,
        DateTime UpdatedAt
    );

    public record TodoAttachmentDto(
        Guid Id,
        string FileName,
        string FilePath,
        string ContentType,
        long FileSize,
        string UserId,
        DateTime CreatedAt,
        DateTime UpdatedAt
    );
}