using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineBookStore.Domain.Entities;

namespace OnlineBookStore.Data.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasData(
            new Category { Id = 1, Name = "Klassik Ədəbiyyat" },
            new Category { Id = 2, Name = "Roman" },
            new Category { Id = 3, Name = "Distopiya" },
            new Category { Id = 4, Name = "Proqramlaşdırma" }
        );
    }
}
