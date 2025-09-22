using Barber.Application.Images.Models;
using Barber.Application.Images.Service;
using Barber.Infrastructure.Exceptions;
using Barber.Persistence.DataContext;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;

namespace Barber.Infrastructure.Images.Service;

public class ImageService(IWebHostEnvironment webHostEnvironment, AppDbContext context) : IImageService
{
    public async ValueTask<bool> SaveImage(ImageCreateModel image)
    {
        var userProfile = await context.UserProfiles
            .FirstOrDefaultAsync(u => u.Id == image.BarberId);

        if (userProfile == null)
            throw new Exception("❌ UserProfile topilmadi, shuning uchun rasmni saqlab bo‘lmaydi.");

        var extention = new MethodExtention(webHostEnvironment);
        var picturepa = await extention.AddPictureAndGetPath(image.ImageUrl);

        var newImage = new Domain.Imagies.Images()
        {
            Id = Guid.NewGuid(),
            ImagePath = picturepa,
            BarberId = image.BarberId,
            UserProfileId = image.BarberId,
            Name = image.Name,
            Description = image.Description,
            Price = image.Price,
        };
        await context.Images.AddRangeAsync(newImage);
        await context.SaveChangesAsync();
        return true;
    }

    public async ValueTask<ICollection<Domain.Imagies.Images>> GetWorkingByBarberId(Guid barberId)
    {
        var result = await context.Images.Where(i => i.BarberId == barberId).ToListAsync();
        return result;
    }
}