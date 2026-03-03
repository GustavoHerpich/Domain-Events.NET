using Domain.Entities.Orders;
using Domain.Entities.Payments;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.DataBase.Configurations;

public sealed class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
  public void Configure(EntityTypeBuilder<Payment> builder)
  {
    builder.HasKey(payment => payment.Id);
    builder.Property(payment => payment.Id).ValueGeneratedNever();

    builder.Property(payment => payment.OrderId).IsRequired();
    builder.Property(payment => payment.Amount).HasPrecision(18, 2).IsRequired();
    builder.Property(payment => payment.Status).HasConversion<int>().IsRequired();
    builder.Property(payment => payment.ExternalReference).HasMaxLength(120);
    builder.Property(payment => payment.RejectionReason).HasMaxLength(500);
    builder.Property(payment => payment.CreatedOnUtc).IsRequired();
    builder.Property(payment => payment.CompletedOnUtc);

    builder.HasIndex(payment => payment.OrderId).IsUnique();

    builder
      .HasOne<Order>()
      .WithMany()
      .HasForeignKey(payment => payment.OrderId)
      .OnDelete(DeleteBehavior.Restrict);

    builder.Ignore(payment => payment.DomainEvents);
  }
}
