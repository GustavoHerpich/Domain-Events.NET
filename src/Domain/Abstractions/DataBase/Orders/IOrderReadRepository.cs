using Domain.Entities.Orders;
using SharedKernel.DataBase;

namespace Domain.Abstractions.DataBase.Orders;

public interface IOrderReadRepository : IRepositoryQuery<Order>
{
  Task<Order?> GetByIdWithItemsAsync(Guid orderId, CancellationToken cancellationToken = default);

  Task<IReadOnlyList<Order>> ListByCustomerIdAsync(
    Guid customerId,
    CancellationToken cancellationToken = default
  );
}
