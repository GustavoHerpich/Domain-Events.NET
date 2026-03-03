using Domain.Entities.Orders.Events;
using SharedKernel.DomainEvents;
using SharedKernel.Result;

namespace Domain.Entities.Orders;

public sealed class Order : Entity
{
  private readonly List<OrderItem> _items = [];

  private Order(Guid id, Guid customerId)
    : base(id)
  {
    CustomerId = customerId;
  }

  private Order() { }

  public Guid CustomerId { get; private set; }

  public OrderStatus Status { get; private set; } = OrderStatus.Draft;

  public DateTime CreatedOnUtc { get; private set; } = DateTime.UtcNow;

  public DateTime? CancelledOnUtc { get; private set; }

  public DateTime? PaidOnUtc { get; private set; }

  public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

  public decimal TotalAmount => _items.Sum(item => item.LineTotal);

  public static Result<Order> Create(Guid customerId)
  {
    if (customerId == Guid.Empty)
    {
      return Error.Failure("Order.CustomerId.Empty", "Order customer id cannot be empty.");
    }

    return new Order(Guid.NewGuid(), customerId);
  }

  public Result AddItem(Guid productId, string productName, decimal unitPrice, int quantity)
  {
    if (Status != OrderStatus.Draft)
    {
      return Result.Failure(
        Error.Failure("Order.State.InvalidForUpdate", "Only draft orders can be updated.")
      );
    }

    Result<OrderItem> orderItemResult = OrderItem.Create(
      productId,
      productName,
      unitPrice,
      quantity
    );
    if (orderItemResult.IsFailure)
    {
      return Result.Failure(orderItemResult.Error);
    }

    OrderItem? existingItem = _items.FirstOrDefault(item => item.ProductId == productId);
    if (existingItem is null)
    {
      _items.Add(orderItemResult.Value);
      return Result.Success();
    }

    return existingItem.IncreaseQuantity(quantity);
  }

  public Result RemoveItem(Guid productId)
  {
    if (Status != OrderStatus.Draft)
    {
      return Result.Failure(
        Error.Failure("Order.State.InvalidForUpdate", "Only draft orders can be updated.")
      );
    }

    if (productId == Guid.Empty)
    {
      return Result.Failure(
        Error.Failure("OrderItem.ProductId.Empty", "Order item product id cannot be empty.")
      );
    }

    OrderItem? item = _items.FirstOrDefault(i => i.ProductId == productId);
    if (item is null)
    {
      return Result.Failure(Error.Failure("OrderItem.NotFound", "Order item was not found."));
    }

    _items.Remove(item);

    return Result.Success();
  }

  public Result Place()
  {
    if (Status != OrderStatus.Draft)
    {
      return Result.Failure(
        Error.Failure("Order.State.InvalidForPlace", "Only draft orders can be placed.")
      );
    }

    if (_items.Count == 0)
    {
      return Result.Failure(
        Error.Failure("Order.Items.Empty", "Order must have at least one item before placing.")
      );
    }

    Status = OrderStatus.Placed;
    Raise(new OrderPlacedDomainEvent(Id, CustomerId, TotalAmount));

    return Result.Success();
  }

  public Result MarkAsPaid()
  {
    if (Status != OrderStatus.Placed)
    {
      return Result.Failure(
        Error.Failure("Order.State.InvalidForPayment", "Only placed orders can be marked as paid.")
      );
    }

    Status = OrderStatus.Paid;
    PaidOnUtc = DateTime.UtcNow;

    return Result.Success();
  }

  public Result Cancel(string reason)
  {
    if (Status == OrderStatus.Cancelled)
    {
      return Result.Failure(
        Error.Failure("Order.State.AlreadyCancelled", "Order is already cancelled.")
      );
    }

    if (Status == OrderStatus.Paid)
    {
      return Result.Failure(
        Error.Failure("Order.State.CannotCancelPaid", "Paid orders cannot be cancelled.")
      );
    }

    if (string.IsNullOrWhiteSpace(reason))
    {
      return Result.Failure(
        Error.Failure("Order.CancelReason.Empty", "Cancellation reason is required.")
      );
    }

    Status = OrderStatus.Cancelled;
    CancelledOnUtc = DateTime.UtcNow;

    return Result.Success();
  }
}
