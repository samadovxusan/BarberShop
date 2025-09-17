using Barber.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Barber.Persistence.Configurations;

public class 
    
    
    
    UserConfiguration : IEntityTypeConfiguration<Clint>
{
    public void Configure(EntityTypeBuilder<Clint> builder)
    {
        builder.HasMany(u => u.UserDevices)
            .WithOne(d => d.Clint)
            .HasForeignKey(d => d.ClintId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}