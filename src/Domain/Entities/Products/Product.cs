using Domain.Entities.Products.Events;
using SharedKernel.DomainEvents;
using SharedKernel.Result;

namespace Domain.Entities.Products;

public sealed class Product : Entity
{
  private Product(Guid id, string sku, string name, decimal unitPrice, int availableStock)
    : base(id)
  {
    Sku = sku;
    Name = name;
    UnitPrice = unitPrice;
    AvailableStock = availableStock;
  }

  private Product() { }

  public string Sku { get; private set; } = string.Empty;

  public string Name { get; private set; } = string.Empty;

  public decimal UnitPrice { get; private set; }

  public int AvailableStock { get; private set; }

  public bool IsActive { get; private set; } = true;

  public static Result<Product> Create(string sku, string name, decimal unitPrice, int initialStock)
  {
    Result validation = ValidateSku(sku);
    if (validation.IsFailure)
    {
      return validation.Error;
    }

    validation = ValidateName(name);
    if (validation.IsFailure)
    {
      return validation.Error;
    }

    validation = ValidateUnitPrice(unitPrice);
    if (validation.IsFailure)
    {
      return validation.Error;
    }

    if (initialStock < 0)
    {
      return Error.Failure("Product.Stock.Negative", "Initial stock cannot be negative.");
    }

    Product product = new(
      Guid.NewGuid(),
      sku.Trim().ToUpperInvariant(),
      name.Trim(),
      unitPrice,
      initialStock
    );

    return product;
  }

  public Result ChangePrice(decimal unitPrice)
  {
    Result validation = ValidateUnitPrice(unitPrice);
    if (validation.IsFailure)
    {
      return validation;
    }

    UnitPrice = unitPrice;

    return Result.Success();
  }

  public Result ReplenishStock(int quantity)
  {
    if (quantity <= 0)
    {
      return Result.Failure(
        Error.Failure(
          "Product.Stock.InvalidReplenishQuantity",
          "Replenish quantity must be greater than zero."
        )
      );
    }

    AvailableStock += quantity;

    return Result.Success();
  }

  public Result ReserveStock(int quantity)
  {
    if (!IsActive)
    {
      return Result.Failure(Error.Failure("Product.Inactive", "Product is inactive."));
    }

    if (quantity <= 0)
    {
      return Result.Failure(
        Error.Failure(
          "Product.Stock.InvalidReserveQuantity",
          "Reserve quantity must be greater than zero."
        )
      );
    }

    if (quantity > AvailableStock)
    {
      return Result.Failure(Error.Failure("Product.Stock.Insufficient", "Insufficient stock."));
    }

    AvailableStock -= quantity;
    Raise(new ProductStockReservedDomainEvent(Id, quantity, AvailableStock));

    return Result.Success();
  }

  public Result Deactivate()
  {
    if (!IsActive)
    {
      return Result.Success();
    }

    IsActive = false;

    return Result.Success();
  }

  private static Result ValidateSku(string sku)
  {
    if (string.IsNullOrWhiteSpace(sku))
    {
      return Result.Failure(Error.Failure("Product.Sku.Empty", "Product SKU cannot be empty."));
    }

    return Result.Success();
  }

  private static Result ValidateName(string name)
  {
    if (string.IsNullOrWhiteSpace(name))
    {
      return Result.Failure(Error.Failure("Product.Name.Empty", "Product name cannot be empty."));
    }

    return Result.Success();
  }

  private static Result ValidateUnitPrice(decimal unitPrice)
  {
    if (unitPrice <= 0)
    {
      return Result.Failure(
        Error.Failure("Product.Price.Invalid", "Product price must be greater than zero.")
      );
    }

    return Result.Success();
  }
}
