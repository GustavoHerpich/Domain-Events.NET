using SharedKernel.DomainEvents;

namespace Domain.Entities.Payments.Events;

public sealed record PaymentRejectedDomainEvent(
  Guid PaymentId,
  Guid OrderId,
  decimal Amount,
  string Reason,
  DateTime OccurredOnUtc
) : IDomainEvent;
