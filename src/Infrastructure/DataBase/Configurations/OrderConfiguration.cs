using Domain.Entities.Customers;
using Domain.Entities.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.DataBase.Configurations;

public sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
  public void Configure(EntityTypeBuilder<Order> builder)
  {
    builder.HasKey(order => order.Id);
    builder.Property(order => order.Id).ValueGeneratedNever();

    builder.Property(order => order.CustomerId).IsRequired();
    builder.Property(order => order.Status).HasConversion<int>().IsRequired();
    builder.Property(order => order.CreatedOnUtc).IsRequired();
    builder.Property(order => order.CancelledOnUtc);
    builder.Property(order => order.PaidOnUtc);

    builder.HasIndex(order => order.CustomerId);
    builder.HasIndex(order => order.Status);

    builder
      .HasMany(order => order.Items)
      .WithOne()
      .HasForeignKey("OrderId")
      .OnDelete(DeleteBehavior.Cascade);

    builder.Navigation(order => order.Items).UsePropertyAccessMode(PropertyAccessMode.Field);

    builder
      .HasOne<Customer>()
      .WithMany()
      .HasForeignKey(order => order.CustomerId)
      .OnDelete(DeleteBehavior.Restrict);

    builder.Ignore(order => order.TotalAmount);
    builder.Ignore(order => order.DomainEvents);
  }
}
