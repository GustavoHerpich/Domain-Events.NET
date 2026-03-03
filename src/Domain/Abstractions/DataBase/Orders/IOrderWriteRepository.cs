using Domain.Entities.Orders;
using SharedKernel.DataBase;

namespace Domain.Abstractions.DataBase.Orders;

public interface IOrderWriteRepository : IRepositoryCommand<Order> { }
