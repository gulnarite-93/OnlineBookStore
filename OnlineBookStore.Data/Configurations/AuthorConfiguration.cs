using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineBookStore.Domain.Entities;

namespace OnlineBookStore.Data.Configurations;

public class AuthorConfiguration : IEntityTypeConfiguration<Author>
{
    public void Configure(EntityTypeBuilder<Author> builder)
    {
        builder.HasKey(a => a.Id);

        builder.Property(a => a.FullName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(a => a.Biography)
            .HasMaxLength(2000);

        builder.HasData(
            new Author
            {
                Id = 1,
                FullName = "Nizami Gəncəvi",
                Biography = "XII əsr Azərbaycan ədəbiyyatının görkəmli şairi və mütəfəkkiri, 'Xəmsə' müəllifi."
            },
            new Author
            {
                Id = 2,
                FullName = "Fyodor Dostoyevski",
                Biography = "Dünya ədəbiyyatının böyük psixoloji roman ustası."
            },
            new Author
            {
                Id = 3,
                FullName = "Corc Oruell",
                Biography = "Siyasi satira və distopik əsərləri ilə tanınan ingilis yazıçısı."
            },
            new Author
            {
                Id = 4,
                FullName = "Robert C. Martin",
                Biography = "Proqram mühəndisliyi və təmiz kod prinsipləri üzrə tanınmış müəllif."
            }
        );
    }
}
