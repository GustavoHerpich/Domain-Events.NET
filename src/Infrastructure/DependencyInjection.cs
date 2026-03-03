using Domain.Abstractions.DataBase.Customers;
using Domain.Abstractions.DataBase.Orders;
using Domain.Abstractions.DataBase.Payments;
using Domain.Abstractions.DataBase.Products;
using Infrastructure.DataBase.Base;
using Infrastructure.DataBase.Repositories.Customers;
using Infrastructure.DataBase.Repositories.Orders;
using Infrastructure.DataBase.Repositories.Payments;
using Infrastructure.DataBase.Repositories.Products;
using Infrastructure.DomainEvents;
using Microsoft.Extensions.DependencyInjection;
using SharedKernel.DataBase;

namespace Infrastructure;

public static class DependencyInjection
{
  public static IServiceCollection AddInfrastructure(this IServiceCollection services)
  {
    services.AddScoped(typeof(IRepositoryCommand<>), typeof(RepositoryCommand<>));
    services.AddScoped(typeof(IRepositoryQuery<>), typeof(RepositoryQuery<>));

    services.AddScoped<ICustomerReadRepository, CustomerReadRepository>();
    services.AddScoped<ICustomerWriteRepository, CustomerWriteRepository>();
    services.AddScoped<IOrderReadRepository, OrderReadRepository>();
    services.AddScoped<IOrderWriteRepository, OrderWriteRepository>();
    services.AddScoped<IOrderItemReadRepository, OrderItemReadRepository>();
    services.AddScoped<IOrderItemWriteRepository, OrderItemWriteRepository>();
    services.AddScoped<IProductReadRepository, ProductReadRepository>();
    services.AddScoped<IProductWriteRepository, ProductWriteRepository>();
    services.AddScoped<IPaymentReadRepository, PaymentReadRepository>();
    services.AddScoped<IPaymentWriteRepository, PaymentWriteRepository>();

    services.AddScoped<IDomainEventsDispatcher, DomainEventsDispatcher>();

    return services;
  }
}
