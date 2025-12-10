using CleanArchtecture_Todo.Domain.Common;

namespace CleanArchtecture_Todo.Domain.Entities
{
    public class TodoItem : BaseEntity
    {
        // 聚合根的外键（私有setter，只能通过聚合根设置）
        public Guid TodoId { get; private set; }

        // 导航属性（只在聚合内部使用）
        public Todo Todo { get; private set; } = null!;

        public string Description { get; private set; } = null!;
        public bool IsCompleted { get; private set; }
        public DateTime? CompletedAt { get; private set; }
        public int Order { get; private set; }

        // 内部构造函数，防止外部直接创建
        internal TodoItem(Todo todo, string description)
        {
            if (todo == null) throw new ArgumentNullException(nameof(todo));

            TodoId = todo.Id;
            Todo = todo;
            Description = description ?? throw new ArgumentNullException(nameof(description));
            IsCompleted = false;
            Order = todo.Items.Count + 1;
        }

        private TodoItem() // EF Core 需要
        {
        }

        // 业务方法
        public void Complete()
        {
            if (IsCompleted)
                throw new DomainException("子项已经完成");

            IsCompleted = true;
            CompletedAt = DateTime.UtcNow;
        }

        public void UpdateDescription(string newDescription)
        {
            if (string.IsNullOrWhiteSpace(newDescription))
                throw new DomainException("描述不能为空");

            Description = newDescription.Trim();
        }

        public void Reorder(int newOrder)
        {
            if (newOrder < 1)
                throw new DomainException("序号必须大于0");

            Order = newOrder;
        }
    }
}
