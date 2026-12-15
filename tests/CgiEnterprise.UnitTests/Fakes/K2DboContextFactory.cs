using CgiEnterprise.Infrastructure.Data.Contexts;
using CgiEnterprise.Infrastructure.Data.Entities.Dbo;
using Microsoft.EntityFrameworkCore;

namespace CgiEnterprise.UnitTests.Fakes;

/// <summary>
/// Creates an isolated in-memory K2 context. InMemory checks LINQ logic only. SQL Server translation
/// (for example <c>newid()</c> defaults and case-insensitive <c>Contains</c>) is not covered here.
/// </summary>
internal static class K2DboContextFactory
{
    public static K2DboContext Create()
    {
        DbContextOptions<K2DboContext> options = new DbContextOptionsBuilder<K2DboContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new TestK2DboContext(options);
    }

    /// <summary>
    /// Production maps <c>member_customer_xref</c> as keyless (the table has no primary key), which InMemory
    /// cannot track. This test-only subclass adds a shadow key so rows can be seeded. Production is unchanged.
    /// </summary>
    private sealed class TestK2DboContext(DbContextOptions<K2DboContext> options) : K2DboContext(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<member_customer_xref>(entity =>
            {
                entity.Property<int>("TestKey").ValueGeneratedOnAdd();
                entity.HasKey("TestKey");
            });
        }
    }
}
