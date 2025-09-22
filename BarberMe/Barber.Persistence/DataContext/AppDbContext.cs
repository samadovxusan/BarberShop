using System.Net.Mime;
using Barber.Domain.Imagies;
using Barber.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace Barber.Persistence.DataContext;

public sealed class AppDbContext : Microsoft.EntityFrameworkCore.DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) :
        base(options)
    {
        Database.EnsureCreated();
    }

    public DbSet<Clint> Clints { get; set; }
    public DbSet<UserDevice> UserDevicees { get; set; }
    public DbSet<UserProfile> UserProfiles { get; set; }
    public DbSet<Images> Images { get; set; }
}