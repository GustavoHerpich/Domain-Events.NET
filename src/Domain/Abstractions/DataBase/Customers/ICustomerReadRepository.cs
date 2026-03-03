using Domain.Entities.Customers;
using SharedKernel.DataBase;

namespace Domain.Abstractions.DataBase.Customers;

public interface ICustomerReadRepository : IRepositoryQuery<Customer>
{
  Task<Customer?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
}
