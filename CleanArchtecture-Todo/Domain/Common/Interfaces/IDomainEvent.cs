using CleanArchitecture.Mediator;

namespace CleanArchtecture_Todo.Domain.Common.Interfaces
{
    public interface IDomainEvent : INotification
    {
        /// <summary>
        /// 事件发生的时间
        /// </summary>
        DateTime OccurredOn { get; }

        /// <summary>
        /// 事件唯一标识
        /// </summary>
        Guid EventId { get; }

        /// <summary>
        /// 事件类型名称
        /// </summary>
        string EventType { get; }
    }
}
