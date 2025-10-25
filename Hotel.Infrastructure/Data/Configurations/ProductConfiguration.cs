using Hotel.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hotel.Infrastructure.Data.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> b)
    {
        b.ToTable("Products");
        b.HasKey(p => p.Id);
        b.Property(p => p.Name)
            .HasMaxLength(100)
            .IsRequired();
        b.Property(p => p.Price)
            .HasColumnType("decimal(18,2)");
        b.Property(p => p.Description)
            .HasMaxLength(500);
    }
}
