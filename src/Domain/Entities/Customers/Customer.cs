using Domain.Entities.Customers.Events;
using SharedKernel.DomainEvents;
using SharedKernel.Result;

namespace Domain.Entities.Customers;

public sealed class Customer : Entity
{
  private Customer(Guid id, string name, string email)
    : base(id)
  {
    Name = name;
    Email = email;
  }

  private Customer() { }

  public string Name { get; private set; } = string.Empty;

  public string Email { get; private set; } = string.Empty;

  public bool IsActive { get; private set; } = true;

  public static Result<Customer> Create(string name, string email)
  {
    Result nameValidation = ValidateName(name);
    if (nameValidation.IsFailure)
    {
      return nameValidation.Error;
    }

    Result emailValidation = ValidateEmail(email);
    if (emailValidation.IsFailure)
    {
      return emailValidation.Error;
    }

    Customer customer = new(Guid.NewGuid(), NormalizeName(name), NormalizeEmail(email));
    customer.Raise(new CustomerRegisteredDomainEvent(customer.Id, customer.Email));

    return customer;
  }

  public Result ChangeName(string name)
  {
    Result validation = ValidateName(name);
    if (validation.IsFailure)
    {
      return validation;
    }

    Name = NormalizeName(name);

    return Result.Success();
  }

  public Result ChangeEmail(string email)
  {
    Result validation = ValidateEmail(email);
    if (validation.IsFailure)
    {
      return validation;
    }

    string normalized = NormalizeEmail(email);
    if (Email == normalized)
    {
      return Result.Success();
    }

    Email = normalized;

    return Result.Success();
  }

  public Result Deactivate()
  {
    if (!IsActive)
    {
      return Result.Failure(
        Error.Failure("Customer.AlreadyInactive", "Customer is already inactive.")
      );
    }

    IsActive = false;

    return Result.Success();
  }

  private static Result ValidateName(string name)
  {
    if (string.IsNullOrWhiteSpace(name))
    {
      return Result.Failure(Error.Failure("Customer.Name.Empty", "Customer name cannot be empty."));
    }

    if (name.Trim().Length < 3)
    {
      return Result.Failure(
        Error.Failure("Customer.Name.TooShort", "Customer name must have at least 3 characters.")
      );
    }

    return Result.Success();
  }

  private static Result ValidateEmail(string email)
  {
    if (string.IsNullOrWhiteSpace(email))
    {
      return Result.Failure(
        Error.Failure("Customer.Email.Empty", "Customer email cannot be empty.")
      );
    }

    string normalized = NormalizeEmail(email);
    if (!normalized.Contains('@') || !normalized.Contains('.'))
    {
      return Result.Failure(Error.Failure("Customer.Email.Invalid", "Customer email is invalid."));
    }

    return Result.Success();
  }

  private static string NormalizeName(string name) => name.Trim();

  private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();
}
