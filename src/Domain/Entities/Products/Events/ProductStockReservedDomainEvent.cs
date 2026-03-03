using SharedKernel.DomainEvents;

namespace Domain.Entities.Products.Events;

public sealed record ProductStockReservedDomainEvent(
  Guid ProductId,
  int ReservedQuantity,
  int RemainingStock,
  DateTime OccurredOnUtc
) : IDomainEvent
{
  public ProductStockReservedDomainEvent(Guid productId, int reservedQuantity, int remainingStock)
    : this(productId, reservedQuantity, remainingStock, DateTime.UtcNow) { }
}
