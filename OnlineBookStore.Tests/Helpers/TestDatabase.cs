using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using OnlineBookStore.Data;
using OnlineBookStore.Domain.Entities;

namespace OnlineBookStore.Tests.Helpers;

public sealed class TestDatabase : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly DbContextOptions<AppDbContext> _options;

    public AppDbContext Context { get; }

    public TestDatabase()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        _options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        Context = new TestAppDbContext(_options);
        Context.Database.EnsureCreated();
    }

    public AppDbContext CreateSeparateContext()
    {
        return new TestAppDbContext(_options);
    }

    public void Dispose()
    {
        Context.Dispose();
        _connection.Dispose();
    }

    private sealed class TestAppDbContext : AppDbContext
    {
        public TestAppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // SQLite does not auto-generate SQL Server rowversion columns on INSERT.
            modelBuilder.Entity<Book>()
                .Property(b => b.RowVersion)
                .HasDefaultValue(Array.Empty<byte>());
        }
    }
}
