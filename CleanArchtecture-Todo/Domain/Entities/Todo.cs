using CleanArchtecture_Todo.Domain.Common;
using CleanArchtecture_Todo.Domain.Common.Interfaces;
using CleanArchtecture_Todo.Domain.Enums;
using CleanArchtecture_Todo.Domain.Events;
using CleanArchtecture_Todo.Domain.ValueObjects;

namespace CleanArchtecture_Todo.Domain.Entities
{

    public class Todo : BaseEntity, IAggregateRoot
    {
        // ========== 聚合根属性 ==========
        public string Title { get; private set; } = null!;
        public string? Description { get; private set; }
        public TodoStatus Status { get; private set; }
        public PriorityLevel Priority { get; private set; }
        public DateTime? DueDate { get; private set; }
        public string OwnerId { get; private set; } = null!;

        // 新增归档相关属性
        public bool IsArchived { get; private set; }
        public DateTime? ArchivedAt { get; private set; }
        public string? ArchivedByUserId { get; private set; }

        // 值对象示例
        public TodoMetadata Metadata { get; private set; }

        // ========== 子实体集合（聚合内部）==========
        private readonly List<TodoItem> _items = new();
        public IReadOnlyCollection<TodoItem> Items => _items.AsReadOnly();

        private readonly List<TodoComment> _comments = new();
        public IReadOnlyCollection<TodoComment> Comments => _comments.AsReadOnly();

        private readonly List<TodoAttachment> _attachments = new();
        public IReadOnlyCollection<TodoAttachment> Attachments => _attachments.AsReadOnly();

        // ========== 构造方法 ==========
        private Todo() // EF Core 需要无参构造
        {
            // 初始化值对象
            Metadata = TodoMetadata.Default();
        }

        public Todo(
            string title,
            string ownerId,
            string? description = null,
            PriorityLevel priority = PriorityLevel.Medium,
            DateTime? dueDate = null)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new DomainException("标题不能为空");

            if (string.IsNullOrWhiteSpace(ownerId))
                throw new DomainException("所有者ID不能为空");

            Title = title.Trim();
            OwnerId = ownerId;
            Description = description;
            Priority = priority;
            DueDate = dueDate;
            Status = TodoStatus.Pending;
            IsArchived = false;

            Metadata = TodoMetadata.CreateNew();

            // 记录领域事件
            AddDomainEvent(new TodoCreatedDomainEvent(this));
        }

        // ========== 业务方法（聚合根的职责）==========

        /// <summary>
        /// 归档待办事项（已修改为使用IDomainEvent版本）
        /// </summary>
        public void Archive(string userId)
        {
            // 业务规则1：只有所有者可以归档
            if (OwnerId != userId)
                throw new DomainException("只有待办事项的所有者可以执行此操作");

            // 业务规则2：已完成或取消的事项才能归档
            if (Status != TodoStatus.Completed && Status != TodoStatus.Cancelled)
                throw new DomainException("只有已完成或已取消的待办事项可以归档");

            // 业务规则3：不能重复归档
            if (IsArchived)
                throw new DomainException("待办事项已经归档");

            // 变更状态
            IsArchived = true;
            ArchivedAt = DateTime.UtcNow;
            ArchivedByUserId = userId;

            // 创建领域事件
            var domainEvent = new TodoArchivedDomainEvent(this);
            AddDomainEvent(domainEvent);
        }

        /// <summary>
        /// 取消归档
        /// </summary>
        public void Unarchive(string userId)
        {
            if (!IsArchived)
                throw new DomainException("待办事项未归档");

            if (OwnerId != userId)
                throw new DomainException("只有所有者可以取消归档");

            IsArchived = false;
            ArchivedAt = null;
            ArchivedByUserId = null;

            AddDomainEvent(new TodoUnarchivedDomainEvent(this));
        }

        /// <summary>
        /// 更新标题
        /// </summary>
        public void UpdateTitle(string newTitle, string userId)
        {
            if (OwnerId != userId)
                throw new DomainException("只有所有者可以修改标题");

            if (string.IsNullOrWhiteSpace(newTitle))
                throw new DomainException("标题不能为空");

            Title = newTitle.Trim();
            Metadata = Metadata.WithUpdatedAt();

            AddDomainEvent(new TodoUpdatedDomainEvent(this, "Title", Title));
        }

        /// <summary>
        /// 完成待办事项
        /// </summary>
        public void Complete(string userId)
        {
            if (OwnerId != userId)
                throw new DomainException("只有所有者可以标记完成");

            if (Status == TodoStatus.Completed)
                throw new DomainException("待办事项已经完成");

            Status = TodoStatus.Completed;
            Metadata = Metadata.WithCompletedAt();

            AddDomainEvent(new TodoCompletedDomainEvent(this));
        }

        // ========== 子实体管理方法（聚合根控制对子实体的访问）==========

        /// <summary>
        /// 添加子项
        /// </summary>
        public TodoItem AddItem(string description, string userId)
        {
            if (OwnerId != userId)
                throw new DomainException("只有所有者可以添加子项");

            // 业务规则：已归档的待办事项不能添加子项
            if (IsArchived)
                throw new DomainException("已归档的待办事项不能修改");

            var item = new TodoItem(this, description);
            _items.Add(item);

            AddDomainEvent(new TodoItemAddedDomainEvent(this, item));
            return item;
        }

        /// <summary>
        /// 移除子项
        /// </summary>
        public void RemoveItem(Guid itemId, string userId)
        {
            if (OwnerId != userId)
                throw new DomainException("只有所有者可以移除子项");

            if (IsArchived)
                throw new DomainException("已归档的待办事项不能修改");

            var item = _items.FirstOrDefault(i => i.Id == itemId);
            if (item == null)
                throw new DomainException($"未找到ID为 {itemId} 的子项");

            _items.Remove(item);
            AddDomainEvent(new TodoItemRemovedDomainEvent(this, item));
        }

        /// <summary>
        /// 添加评论
        /// </summary>
        public TodoComment AddComment(string content, string userId, string? authorName = null)
        {
            // 业务规则：即使不是所有者也可以评论（协作场景）
            if (IsArchived)
                throw new DomainException("已归档的待办事项不能添加评论");

            var comment = new TodoComment(this, content, userId, authorName);
            _comments.Add(comment);

            AddDomainEvent(new CommentAddedDomainEvent(this, comment));
            return comment;
        }

        // ========== 查询方法（聚合根提供对内部的访问）==========

        /// <summary>
        /// 获取所有未完成的子项
        /// </summary>
        public IEnumerable<TodoItem> GetPendingItems()
        {
            return _items.Where(i => !i.IsCompleted);
        }

        /// <summary>
        /// 获取最近的评论
        /// </summary>
        public IEnumerable<TodoComment> GetRecentComments(int count = 10)
        {
            return _comments.OrderByDescending(c => c.CreatedAt).Take(count);
        }

        /// <summary>
        /// 检查用户是否有权限
        /// </summary>
        public bool HasPermission(string userId)
        {
            return OwnerId == userId;
        }

        // ========== 工厂方法 ==========

        /// <summary>
        /// 创建复制的待办事项（保持引用完整性）
        /// </summary>
        public Todo CreateCopy(string newOwnerId)
        {
            var copy = new Todo(Title + " (副本)", newOwnerId, Description, Priority, DueDate);

            // 复制子项（但不复制评论和附件）
            foreach (var item in _items.Where(i => !i.IsCompleted))
            {
                copy.AddItem(item.Description, newOwnerId);
            }

            return copy;
        }
    }
}


