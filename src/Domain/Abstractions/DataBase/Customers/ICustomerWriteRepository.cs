using Domain.Entities.Customers;
using SharedKernel.DataBase;

namespace Domain.Abstractions.DataBase.Customers;

public interface ICustomerWriteRepository : IRepositoryCommand<Customer> { }
