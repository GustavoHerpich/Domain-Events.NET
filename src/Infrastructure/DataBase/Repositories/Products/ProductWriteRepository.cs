using Domain.Abstractions.DataBase.Products;
using Domain.Entities.Products;
using Infrastructure.DataBase.Base;
using Infrastructure.DataBase.Context;

namespace Infrastructure.DataBase.Repositories.Products;

internal sealed class ProductWriteRepository(ApplicationDbContext context)
  : RepositoryCommand<Product>(context),
    IProductWriteRepository { }
