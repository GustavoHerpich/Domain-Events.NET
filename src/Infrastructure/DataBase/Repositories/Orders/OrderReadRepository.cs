using Domain.Abstractions.DataBase.Orders;
using Domain.Entities.Orders;
using Infrastructure.DataBase.Base;
using Infrastructure.DataBase.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.DataBase.Repositories.Orders;

internal sealed class OrderReadRepository(ApplicationDbContext context)
  : RepositoryQuery<Order>(context),
    IOrderReadRepository
{
  public Task<Order?> GetByIdWithItemsAsync(
    Guid orderId,
    CancellationToken cancellationToken = default
  )
  {
    if (orderId == Guid.Empty)
    {
      return Task.FromResult<Order?>(default);
    }

    return Query()
      .Include(order => order.Items)
      .FirstOrDefaultAsync(order => order.Id == orderId, cancellationToken);
  }

  public async Task<IReadOnlyList<Order>> ListByCustomerIdAsync(
    Guid customerId,
    CancellationToken cancellationToken = default
  )
  {
    if (customerId == Guid.Empty)
    {
      return [];
    }

    return await Query()
      .Where(order => order.CustomerId == customerId)
      .OrderByDescending(order => order.CreatedOnUtc)
      .ToListAsync(cancellationToken);
  }
}
