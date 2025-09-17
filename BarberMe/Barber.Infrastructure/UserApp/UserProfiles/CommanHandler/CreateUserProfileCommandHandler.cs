using Barber.Application.UserApp.UserProfiles.Common;
using Barber.Application.UserApp.UserProfiles.Service;
using Barber.Domain.Common.Commands;
using Barber.Infrastructure.Exceptions;


namespace Barber.Infrastructure.UserApp.UserProfiles.CommanHandler;

public class CreateUserProfileCommandHandler(IUserProfileService service)
    : ICommandHandler<CreateUserProfileCommand, bool>

{
    public async Task<bool> Handle(CreateUserProfileCommand request, CancellationToken cancellationToken)
    {
        var result = await service.CreateAsync(request.CreateUserProfile, cancellationToken: cancellationToken);
        return result != null;
    }
}