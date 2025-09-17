using AutoMapper;
using Barber.Application.UserApp.Users.Models.RequestModels;
using Barber.Domain.Users;

namespace Barber.Infrastructure.UserApp.Users.Mappers;

public class UserMapper : Profile
{
    public UserMapper()
    {
        CreateMap<Clint, UpdateUser>().ReverseMap();
        CreateMap<Clint, CreateUser>().ReverseMap();
    }
}