using Domain.Entities.Payments.Events;
using SharedKernel.DomainEvents;
using SharedKernel.Result;

namespace Domain.Entities.Payments;

public sealed class Payment : Entity
{
  private Payment(Guid id, Guid orderId, decimal amount)
    : base(id)
  {
    OrderId = orderId;
    Amount = amount;
  }

  private Payment() { }

  public Guid OrderId { get; private set; }

  public decimal Amount { get; private set; }

  public PaymentStatus Status { get; private set; } = PaymentStatus.Pending;

  public string? ExternalReference { get; private set; }

  public string? RejectionReason { get; private set; }

  public DateTime CreatedOnUtc { get; private set; } = DateTime.UtcNow;

  public DateTime? CompletedOnUtc { get; private set; }

  public static Result<Payment> Create(Guid orderId, decimal amount)
  {
    if (orderId == Guid.Empty)
    {
      return Error.Failure("Payment.OrderId.Empty", "Payment order id cannot be empty.");
    }

    if (amount <= 0)
    {
      return Error.Failure("Payment.Amount.Invalid", "Payment amount must be greater than zero.");
    }

    return new Payment(Guid.NewGuid(), orderId, amount);
  }

  public Result Approve(string externalReference)
  {
    if (Status != PaymentStatus.Pending)
    {
      return Result.Failure(
        Error.Failure("Payment.State.InvalidForApproval", "Only pending payments can be approved.")
      );
    }

    if (string.IsNullOrWhiteSpace(externalReference))
    {
      return Result.Failure(
        Error.Failure(
          "Payment.ExternalReference.Empty",
          "External reference is required to approve a payment."
        )
      );
    }

    Status = PaymentStatus.Approved;
    ExternalReference = externalReference.Trim();
    CompletedOnUtc = DateTime.UtcNow;

    Raise(
      new PaymentApprovedDomainEvent(Id, OrderId, Amount, ExternalReference, CompletedOnUtc.Value)
    );

    return Result.Success();
  }

  public Result Reject(string reason)
  {
    if (Status != PaymentStatus.Pending)
    {
      return Result.Failure(
        Error.Failure("Payment.State.InvalidForRejection", "Only pending payments can be rejected.")
      );
    }

    if (string.IsNullOrWhiteSpace(reason))
    {
      return Result.Failure(Error.Failure("Payment.Reason.Empty", "Rejection reason is required."));
    }

    Status = PaymentStatus.Rejected;
    RejectionReason = reason.Trim();
    CompletedOnUtc = DateTime.UtcNow;

    Raise(
      new PaymentRejectedDomainEvent(Id, OrderId, Amount, RejectionReason, CompletedOnUtc.Value)
    );

    return Result.Success();
  }
}
