using Barber.Domain.Imagies;
using Barber.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Barber.Persistence.Configurations;

public class ImagesConfiguration : IEntityTypeConfiguration<Images>
{
    public void Configure(EntityTypeBuilder<Images> builder)
    {
        builder.HasKey(x => x.Id);
        builder.HasOne<UserProfile>(i => i.UserProfile)
            .WithMany(b => b.Images)
            .HasForeignKey(i => i.BarberId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}