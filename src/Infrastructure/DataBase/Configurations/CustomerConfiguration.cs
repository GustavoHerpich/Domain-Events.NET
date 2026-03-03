using Domain.Entities.Customers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.DataBase.Configurations;

public sealed class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
  public void Configure(EntityTypeBuilder<Customer> builder)
  {
    builder.HasKey(customer => customer.Id);
    builder.Property(customer => customer.Id).ValueGeneratedNever();

    builder.Property(customer => customer.Name).IsRequired().HasMaxLength(200);
    builder.Property(customer => customer.Email).IsRequired().HasMaxLength(200);
    builder.Property(customer => customer.IsActive).IsRequired();

    builder.HasIndex(customer => customer.Email).IsUnique();

    builder.Ignore(customer => customer.DomainEvents);
  }
}
