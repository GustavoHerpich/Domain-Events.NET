using Domain.Entities.Payments;
using SharedKernel.DataBase;

namespace Domain.Abstractions.DataBase.Payments;

public interface IPaymentReadRepository : IRepositoryQuery<Payment>
{
  Task<Payment?> GetByOrderIdAsync(Guid orderId, CancellationToken cancellationToken = default);

  Task<IReadOnlyList<Payment>> ListByStatusAsync(
    PaymentStatus status,
    CancellationToken cancellationToken = default
  );
}
