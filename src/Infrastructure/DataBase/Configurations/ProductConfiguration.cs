using Domain.Entities.Products;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.DataBase.Configurations;

public sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
  public void Configure(EntityTypeBuilder<Product> builder)
  {
    builder.HasKey(product => product.Id);
    builder.Property(product => product.Id).ValueGeneratedNever();

    builder.Property(product => product.Sku).IsRequired().HasMaxLength(64);
    builder.Property(product => product.Name).IsRequired().HasMaxLength(200);
    builder.Property(product => product.UnitPrice).HasPrecision(18, 2).IsRequired();
    builder.Property(product => product.AvailableStock).IsRequired();
    builder.Property(product => product.IsActive).IsRequired();

    builder.HasIndex(product => product.Sku).IsUnique();

    builder.Ignore(product => product.DomainEvents);
  }
}
