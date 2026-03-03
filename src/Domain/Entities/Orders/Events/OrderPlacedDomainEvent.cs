using SharedKernel.DomainEvents;

namespace Domain.Entities.Orders.Events;

public sealed record OrderPlacedDomainEvent(
  Guid OrderId,
  Guid CustomerId,
  decimal TotalAmount,
  DateTime OccurredOnUtc
) : IDomainEvent
{
  public OrderPlacedDomainEvent(Guid orderId, Guid customerId, decimal totalAmount)
    : this(orderId, customerId, totalAmount, DateTime.UtcNow) { }
}
