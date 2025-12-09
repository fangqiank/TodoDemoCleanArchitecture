using CleanArchtecture_Todo.Domain.Common.Interfaces;

namespace CleanArchtecture_Todo.Domain.Common
{
    public class BaseEntity
    {
        private readonly List<IDomainEvent> _domainEvents = new();

        /// <summary>
        /// 实体唯一标识
        /// </summary>
        public Guid Id { get; protected set; } = Guid.NewGuid();

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreatedAt { get; protected set; } = DateTime.UtcNow;

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpdatedAt { get; protected set; } = DateTime.UtcNow;

        /// <summary>
        /// 只读的领域事件列表
        /// </summary>
        public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

        /// <summary>
        /// 添加领域事件
        /// </summary>
        /// <param name="domainEvent">领域事件</param>
        protected void AddDomainEvent(IDomainEvent domainEvent)
        {
            if (domainEvent == null)
                throw new ArgumentNullException(nameof(domainEvent));

            _domainEvents.Add(domainEvent);
        }

        /// <summary>
        /// 添加多个领域事件
        /// </summary>
        protected void AddDomainEvents(IEnumerable<IDomainEvent> domainEvents)
        {
            foreach (var domainEvent in domainEvents)
            {
                AddDomainEvent(domainEvent);
            }
        }

        /// <summary>
        /// 清除所有领域事件
        /// </summary>
        public void ClearDomainEvents()
        {
            _domainEvents.Clear();
        }

        /// <summary>
        /// 获取并清除所有领域事件
        /// </summary>
        public IReadOnlyCollection<IDomainEvent> PopDomainEvents()
        {
            var events = _domainEvents.ToList();
            ClearDomainEvents();
            return events;
        }

        /// <summary>
        /// 更新时间戳
        /// </summary>
        protected void UpdateTimestamp()
        {
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
