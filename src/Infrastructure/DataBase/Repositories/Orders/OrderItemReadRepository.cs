using Domain.Abstractions.DataBase.Orders;
using Domain.Entities.Orders;
using Infrastructure.DataBase.Base;
using Infrastructure.DataBase.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.DataBase.Repositories.Orders;

internal sealed class OrderItemReadRepository(ApplicationDbContext context)
  : RepositoryQuery<OrderItem>(context),
    IOrderItemReadRepository
{
  public async Task<IReadOnlyList<OrderItem>> ListByOrderIdAsync(
    Guid orderId,
    CancellationToken cancellationToken = default
  )
  {
    if (orderId == Guid.Empty)
    {
      return [];
    }

    return await Query()
      .Where(item => EF.Property<Guid>(item, "OrderId") == orderId)
      .ToListAsync(cancellationToken);
  }
}
