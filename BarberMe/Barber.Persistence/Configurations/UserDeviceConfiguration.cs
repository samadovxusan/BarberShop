using Barber.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Barber.Persistence.Configurations;

public class UserDeviceConfiguration : IEntityTypeConfiguration<UserDevice>
{
    public void Configure(EntityTypeBuilder<UserDevice> builder)
    {
        builder
            .HasOne(u => u.Clint)
            .WithMany(u => u.UserDevices)
            .HasForeignKey(u => u.ClintId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}