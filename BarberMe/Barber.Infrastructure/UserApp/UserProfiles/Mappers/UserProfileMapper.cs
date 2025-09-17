using AutoMapper;
using Barber.Application.UserApp.UserProfiles.Models.RequestModels;
using Barber.Domain.Users;

namespace Barber.Infrastructure.UserApp.UserProfiles.Mappers;

public class UserProfileMapper : Profile
{
    private int CalculateAge(DateTime birthDate)
    {
        var today = DateTime.Today;
        var age = today.Year - birthDate.Year;
        if (birthDate.Date > today.AddYears(-age)) age--;
        return age;
    }

    public UserProfileMapper()
    {
        CreateMap<CreateUserProfile, UserProfile>()

            //.ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => DateTime.SpecifyKind(src.DateOfBirth, DateTimeKind.Utc)))
            .ReverseMap();
        CreateMap<UpdateUserProfile, UserProfile>()
            .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));
    }
}