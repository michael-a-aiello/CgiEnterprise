using Microsoft.EntityFrameworkCore;

namespace CgiEnterprise.Infrastructure.Persistence;

// The EF Core database session. Entities and DbSets are added in later steps.
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
}
