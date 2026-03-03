using Domain.Entities.Products;
using SharedKernel.DataBase;

namespace Domain.Abstractions.DataBase.Products;

public interface IProductWriteRepository : IRepositoryCommand<Product> { }
