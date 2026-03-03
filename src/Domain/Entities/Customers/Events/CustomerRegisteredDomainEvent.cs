using SharedKernel.DomainEvents;

namespace Domain.Entities.Customers.Events;

public sealed record CustomerRegisteredDomainEvent(
  Guid CustomerId,
  string Email,
  DateTime OccurredOnUtc
) : IDomainEvent
{
  public CustomerRegisteredDomainEvent(Guid customerId, string email)
    : this(customerId, email, DateTime.UtcNow) { }
}
