using Cafebee.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cafebee.Api.Data.Configurations;

public class ContactMessageConfiguration : IEntityTypeConfiguration<ContactMessage>
{
    public void Configure(EntityTypeBuilder<ContactMessage> builder)
    {
        builder.Property(c => c.Name).HasMaxLength(80).IsRequired();
        builder.Property(c => c.Email).HasMaxLength(120).IsRequired();
        builder.Property(c => c.Subject).HasMaxLength(120).IsRequired();
        builder.Property(c => c.Message).HasMaxLength(2000).IsRequired();
    }
}
