using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Barber.Persistence.DataContext;

public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        optionsBuilder.UseNpgsql(
            "User ID=postgres;Password=postgres;Host=localhost;Port=5432;Database=BarberDB;IncludeErrorDetail = true");

        return new AppDbContext(optionsBuilder.Options);
    }
}