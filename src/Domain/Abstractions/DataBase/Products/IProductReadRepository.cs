using Domain.Entities.Products;
using SharedKernel.DataBase;

namespace Domain.Abstractions.DataBase.Products;

public interface IProductReadRepository : IRepositoryQuery<Product>
{
  Task<Product?> GetBySkuAsync(string sku, CancellationToken cancellationToken = default);

  Task<IReadOnlyList<Product>> ListActiveAsync(CancellationToken cancellationToken = default);
}
