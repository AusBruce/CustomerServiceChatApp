using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace API.Data;

// EF metadata and script commands need the provider, never a host or a configured database.
public sealed class DesignTimeDataContextFactory : IDesignTimeDbContextFactory<DataContext>
{
    public DataContext CreateDbContext(string[] args) =>
        new(new DbContextOptionsBuilder<DataContext>().UseSqlServer().Options);
}
