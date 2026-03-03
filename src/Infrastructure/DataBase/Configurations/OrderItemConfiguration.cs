using Domain.Entities.Orders;
using Domain.Entities.Products;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.DataBase.Configurations;

public sealed class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
  public void Configure(EntityTypeBuilder<OrderItem> builder)
  {
    builder.HasKey(item => item.Id);
    builder.Property(item => item.Id).ValueGeneratedNever();

    builder.Property<Guid>("OrderId").IsRequired();
    builder.HasIndex("OrderId");

    builder.Property(item => item.ProductId).IsRequired();
    builder.Property(item => item.ProductName).IsRequired().HasMaxLength(200);
    builder.Property(item => item.UnitPrice).HasPrecision(18, 2).IsRequired();
    builder.Property(item => item.Quantity).IsRequired();

    builder
      .HasOne<Product>()
      .WithMany()
      .HasForeignKey(item => item.ProductId)
      .OnDelete(DeleteBehavior.Restrict);

    builder.Ignore(item => item.LineTotal);
    builder.Ignore(item => item.DomainEvents);
  }
}
