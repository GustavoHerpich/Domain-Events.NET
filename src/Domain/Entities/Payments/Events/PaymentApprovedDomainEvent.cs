using SharedKernel.DomainEvents;

namespace Domain.Entities.Payments.Events;

public sealed record PaymentApprovedDomainEvent(
  Guid PaymentId,
  Guid OrderId,
  decimal Amount,
  string ExternalReference,
  DateTime OccurredOnUtc
) : IDomainEvent;
