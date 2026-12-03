using Cafebee.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cafebee.Api.Data.Configurations;

public class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
{
    public void Configure(EntityTypeBuilder<Reservation> builder)
    {
        builder.Property(r => r.CustomerName).HasMaxLength(80).IsRequired();
        builder.Property(r => r.Email).HasMaxLength(120).IsRequired();
        builder.Property(r => r.Phone).HasMaxLength(30).IsRequired();
        builder.Property(r => r.Notes).HasMaxLength(300);
        builder.Property(r => r.Status).HasConversion<string>().HasMaxLength(20);
        builder.HasIndex(r => r.Date);
        builder.Property(r => r.Code).HasMaxLength(ReferenceCode.Length).IsRequired();
        builder.HasIndex(r => r.Code).IsUnique();
    }
}
