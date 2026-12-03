using Cafebee.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cafebee.Api.Data.Configurations;

public class MenuItemConfiguration : IEntityTypeConfiguration<MenuItem>
{
    public void Configure(EntityTypeBuilder<MenuItem> builder)
    {
        builder.Property(m => m.Name).HasMaxLength(80).IsRequired();
        builder.Property(m => m.Description).HasMaxLength(400);
        builder.Property(m => m.ImageUrl).HasMaxLength(500);

        // SQLite has no decimal type; storing as REAL lets the database sort and sum prices.
        builder.Property(m => m.Price).HasConversion<double>();

        builder.HasIndex(m => m.CategoryId);
        builder.Property(m => m.Translations).StoredAsJson();

        // Stock can never go negative, even if two orders race for the last unit.
        builder.ToTable(t => t.HasCheckConstraint("CK_MenuItem_Stock", "\"Stock\" >= 0"));
    }
}
