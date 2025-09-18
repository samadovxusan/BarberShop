using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Barber.Persistence.DataContext;

public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        optionsBuilder.UseNpgsql(
            "Host=95.47.238.221;Port=5432;Database=BarberD;Username=postgres;Password=pgbest");

        return new AppDbContext(optionsBuilder.Options);
    }
}