using Domain.Abstractions.DataBase.Payments;
using Domain.Entities.Payments;
using Infrastructure.DataBase.Base;
using Infrastructure.DataBase.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.DataBase.Repositories.Payments;

internal sealed class PaymentReadRepository(ApplicationDbContext context)
  : RepositoryQuery<Payment>(context),
    IPaymentReadRepository
{
  public Task<Payment?> GetByOrderIdAsync(
    Guid orderId,
    CancellationToken cancellationToken = default
  )
  {
    if (orderId == Guid.Empty)
    {
      return Task.FromResult<Payment?>(default);
    }

    return Query().FirstOrDefaultAsync(payment => payment.OrderId == orderId, cancellationToken);
  }

  public async Task<IReadOnlyList<Payment>> ListByStatusAsync(
    PaymentStatus status,
    CancellationToken cancellationToken = default
  ) =>
    await Query()
      .Where(payment => payment.Status == status)
      .OrderByDescending(payment => payment.CreatedOnUtc)
      .ToListAsync(cancellationToken);
}
