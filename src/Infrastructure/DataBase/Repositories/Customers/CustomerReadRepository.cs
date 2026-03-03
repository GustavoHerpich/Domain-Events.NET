using Domain.Abstractions.DataBase.Customers;
using Domain.Entities.Customers;
using Infrastructure.DataBase.Base;
using Infrastructure.DataBase.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.DataBase.Repositories.Customers;

internal sealed class CustomerReadRepository(ApplicationDbContext context)
  : RepositoryQuery<Customer>(context),
    ICustomerReadRepository
{
  public Task<Customer?> GetByEmailAsync(
    string email,
    CancellationToken cancellationToken = default
  )
  {
    if (string.IsNullOrWhiteSpace(email))
    {
      return Task.FromResult<Customer?>(default);
    }

    string normalizedEmail = email.Trim().ToLowerInvariant();

    return Query()
      .FirstOrDefaultAsync(customer => customer.Email == normalizedEmail, cancellationToken);
  }
}
