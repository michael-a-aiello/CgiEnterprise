using Microsoft.EntityFrameworkCore;

namespace CgiEnterprise.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
}
