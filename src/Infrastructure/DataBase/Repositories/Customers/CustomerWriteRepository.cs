using Domain.Abstractions.DataBase.Customers;
using Domain.Entities.Customers;
using Infrastructure.DataBase.Base;
using Infrastructure.DataBase.Context;

namespace Infrastructure.DataBase.Repositories.Customers;

internal sealed class CustomerWriteRepository(ApplicationDbContext context)
  : RepositoryCommand<Customer>(context),
    ICustomerWriteRepository { }
