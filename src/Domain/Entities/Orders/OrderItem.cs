using SharedKernel.DomainEvents;
using SharedKernel.Result;

namespace Domain.Entities.Orders;

public sealed class OrderItem : Entity
{
  private OrderItem(Guid id, Guid productId, string productName, decimal unitPrice, int quantity)
    : base(id)
  {
    ProductId = productId;
    ProductName = productName;
    UnitPrice = unitPrice;
    Quantity = quantity;
  }

  private OrderItem() { }

  public Guid ProductId { get; private set; }

  public string ProductName { get; private set; } = string.Empty;

  public decimal UnitPrice { get; private set; }

  public int Quantity { get; private set; }

  public decimal LineTotal => UnitPrice * Quantity;

  internal static Result<OrderItem> Create(
    Guid productId,
    string productName,
    decimal unitPrice,
    int quantity
  )
  {
    if (productId == Guid.Empty)
    {
      return Error.Failure("OrderItem.ProductId.Empty", "Order item product id cannot be empty.");
    }

    if (string.IsNullOrWhiteSpace(productName))
    {
      return Error.Failure(
        "OrderItem.ProductName.Empty",
        "Order item product name cannot be empty."
      );
    }

    if (unitPrice <= 0)
    {
      return Error.Failure(
        "OrderItem.UnitPrice.Invalid",
        "Order item unit price must be greater than zero."
      );
    }

    if (quantity <= 0)
    {
      return Error.Failure(
        "OrderItem.Quantity.Invalid",
        "Order item quantity must be greater than zero."
      );
    }

    return new OrderItem(Guid.NewGuid(), productId, productName.Trim(), unitPrice, quantity);
  }

  internal Result IncreaseQuantity(int quantity)
  {
    if (quantity <= 0)
    {
      return Result.Failure(
        Error.Failure(
          "OrderItem.Quantity.Increase.Invalid",
          "Increase quantity must be greater than zero."
        )
      );
    }

    Quantity += quantity;

    return Result.Success();
  }
}
