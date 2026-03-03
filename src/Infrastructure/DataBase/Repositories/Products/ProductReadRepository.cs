using Domain.Abstractions.DataBase.Products;
using Domain.Entities.Products;
using Infrastructure.DataBase.Base;
using Infrastructure.DataBase.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.DataBase.Repositories.Products;

internal sealed class ProductReadRepository(ApplicationDbContext context)
  : RepositoryQuery<Product>(context),
    IProductReadRepository
{
  public Task<Product?> GetBySkuAsync(string sku, CancellationToken cancellationToken = default)
  {
    if (string.IsNullOrWhiteSpace(sku))
    {
      return Task.FromResult<Product?>(default);
    }

    string normalizedSku = sku.Trim().ToUpperInvariant();

    return Query().FirstOrDefaultAsync(product => product.Sku == normalizedSku, cancellationToken);
  }

  public async Task<IReadOnlyList<Product>> ListActiveAsync(
    CancellationToken cancellationToken = default
  ) =>
    await Query()
      .Where(product => product.IsActive)
      .OrderBy(product => product.Name)
      .ToListAsync(cancellationToken);
}
