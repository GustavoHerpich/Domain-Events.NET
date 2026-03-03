using Domain.Abstractions.DataBase.Orders;
using Domain.Entities.Orders;
using Infrastructure.DataBase.Base;
using Infrastructure.DataBase.Context;

namespace Infrastructure.DataBase.Repositories.Orders;

internal sealed class OrderItemWriteRepository(ApplicationDbContext context)
  : RepositoryCommand<OrderItem>(context),
    IOrderItemWriteRepository { }
