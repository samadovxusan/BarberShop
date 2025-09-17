using AutoMapper;
using Barber.Application.UserApp.Auth.Commands;
using Barber.Domain.Users;

namespace Barber.Infrastructure.UserApp.Auth.Mappers;

public class AuthMapper : Profile
{
    public AuthMapper()
    {
        CreateMap<LoginByGoogleCommand, Clint>().ReverseMap();
    }
}