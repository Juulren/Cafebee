using Cafebee.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cafebee.Api.Data.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.Property(o => o.CustomerName).HasMaxLength(80).IsRequired();
        builder.Property(o => o.CustomerPhone).HasMaxLength(30).IsRequired();
        builder.Property(o => o.Notes).HasMaxLength(300);
        builder.Property(o => o.Total).HasConversion<double>();
        builder.Property(o => o.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(o => o.Type).HasConversion<string>().HasMaxLength(20);

        builder.HasMany(o => o.Items)
               .WithOne()
               .HasForeignKey(i => i.OrderId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.Ignore(o => o.IsEditable);
        builder.HasIndex(o => o.Status);
        builder.Property(o => o.TrackingCode).HasMaxLength(ReferenceCode.Length).IsRequired();
        builder.HasIndex(o => o.TrackingCode).IsUnique();
    }
}

public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.Property(i => i.MenuItemName).HasMaxLength(80).IsRequired();
        builder.Property(i => i.UnitPrice).HasConversion<double>();
        builder.Ignore(i => i.Subtotal);

        // Keep the order line even if the menu item is deleted later.
        builder.HasOne<MenuItem>()
               .WithMany()
               .HasForeignKey(i => i.MenuItemId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
