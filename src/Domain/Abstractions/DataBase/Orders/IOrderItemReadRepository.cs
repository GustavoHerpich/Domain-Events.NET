using Domain.Entities.Orders;
using SharedKernel.DataBase;

namespace Domain.Abstractions.DataBase.Orders;

public interface IOrderItemReadRepository : IRepositoryQuery<OrderItem>
{
  Task<IReadOnlyList<OrderItem>> ListByOrderIdAsync(
    Guid orderId,
    CancellationToken cancellationToken = default
  );
}
