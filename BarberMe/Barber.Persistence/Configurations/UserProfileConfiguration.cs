using Barber.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Barber.Persistence.Configurations;

public class UserProfileConfiguration : IEntityTypeConfiguration<UserProfile>
{
    public void Configure(EntityTypeBuilder<UserProfile> builder)
    {
        builder.HasOne(p => p.Clint)
            .WithOne(u => u.UserProfile)
            .HasForeignKey<UserProfile>(p => p.ClintId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}