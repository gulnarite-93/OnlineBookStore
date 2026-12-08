using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineBookStore.Domain.Entities;

namespace OnlineBookStore.Data.Configurations;

public class BookConfiguration : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        builder.HasKey(b => b.Id);

        builder.Property(b => b.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.HasIndex(b => b.Title);

        builder.Property(b => b.Description)
            .HasMaxLength(2000);

        builder.Property(b => b.Isbn)
            .IsRequired()
            .HasMaxLength(20);

        builder.HasIndex(b => b.Isbn)
            .IsUnique();

        builder.Property(b => b.Price)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.Property(b => b.StockQuantity)
            .IsRequired();

        builder.Property(b => b.PublishedYear)
            .IsRequired();

        builder.Property(b => b.CoverImageUrl)
            .HasMaxLength(500);

        builder.Property(b => b.CreatedAt)
            .IsRequired();

        builder.Property(b => b.RowVersion)
            .IsRowVersion();

        builder.HasOne(b => b.Author)
            .WithMany(a => a.Books)
            .HasForeignKey(b => b.AuthorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(b => b.Category)
            .WithMany(c => c.Books)
            .HasForeignKey(b => b.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        var seedDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        builder.HasData(
            new Book
            {
                Id = 1,
                Title = "Leyli və Məcnun",
                Description = "Nizami Gəncəvinin məşhur məhəbbət poeması.",
                Isbn = "9789952360011",
                Price = 14.50m,
                StockQuantity = 25,
                PublishedYear = 1188,
                CoverImageUrl = null,
                CreatedAt = seedDate,
                AuthorId = 1,
                CategoryId = 1
            },
            new Book
            {
                Id = 2,
                Title = "Yeddi Gözəl",
                Description = "Şərq ədəbiyyatının şah əsərlərindən biri olan mənzum poema.",
                Isbn = "9789952360028",
                Price = 16.00m,
                StockQuantity = 18,
                PublishedYear = 1197,
                CoverImageUrl = null,
                CreatedAt = seedDate,
                AuthorId = 1,
                CategoryId = 1
            },
            new Book
            {
                Id = 3,
                Title = "Cinayət və Cəza",
                Description = "Raskolnikovun daxili sarsıntıları və vicdan mübarizəsindən bəhs edən roman.",
                Isbn = "9789952360035",
                Price = 18.90m,
                StockQuantity = 30,
                PublishedYear = 1866,
                CoverImageUrl = null,
                CreatedAt = seedDate,
                AuthorId = 2,
                CategoryId = 2
            },
            new Book
            {
                Id = 4,
                Title = "Karamazov Qardaşları",
                Description = "İnam, əxlaq və insan təbiəti haqqında fəlsəfi roman.",
                Isbn = "9789952360042",
                Price = 22.50m,
                StockQuantity = 15,
                PublishedYear = 1880,
                CoverImageUrl = null,
                CreatedAt = seedDate,
                AuthorId = 2,
                CategoryId = 2
            },
            new Book
            {
                Id = 5,
                Title = "1984",
                Description = "Totalitar rejim və düşüncə azadlığı haqqında klassik distopiya.",
                Isbn = "9789952360059",
                Price = 15.00m,
                StockQuantity = 40,
                PublishedYear = 1949,
                CoverImageUrl = null,
                CreatedAt = seedDate,
                AuthorId = 3,
                CategoryId = 3
            },
            new Book
            {
                Id = 6,
                Title = "Heyvanıstan",
                Description = "Hakimiyyət və cəmiyyət münasibətlərini əks etdirən alleqorik povest.",
                Isbn = "9789952360066",
                Price = 11.50m,
                StockQuantity = 35,
                PublishedYear = 1945,
                CoverImageUrl = null,
                CreatedAt = seedDate,
                AuthorId = 3,
                CategoryId = 3
            },
            new Book
            {
                Id = 7,
                Title = "Clean Code",
                Description = "Oxunaqlı və dayanıqlı proqram kodu yazmaq üçün prinsiplər və təcrübələr.",
                Isbn = "9780132350884",
                Price = 54.00m,
                StockQuantity = 12,
                PublishedYear = 2008,
                CoverImageUrl = null,
                CreatedAt = seedDate,
                AuthorId = 4,
                CategoryId = 4
            },
            new Book
            {
                Id = 8,
                Title = "Clean Architecture",
                Description = "Proqram sistemlərinin strukturu və arxitektura prinsipləri haqqında bələdçi.",
                Isbn = "9780134494166",
                Price = 58.00m,
                StockQuantity = 10,
                PublishedYear = 2017,
                CoverImageUrl = null,
                CreatedAt = seedDate,
                AuthorId = 4,
                CategoryId = 4
            }
        );
    }
}
