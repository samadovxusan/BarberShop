using Barber.Application.UserApp.UserProfiles.Common;
using Barber.Application.UserApp.UserProfiles.Service;
using Barber.Domain.Common.Commands;

namespace Barber.Infrastructure.UserApp.UserProfiles.CommanHandler;

public class DaleteUserProfileCommandHandler(IUserProfileService service)
    : ICommandHandler<DeleteUserProfileCommand, bool>
{
    public async Task<bool> Handle(DeleteUserProfileCommand request, CancellationToken cancellationToken)
    {
        var result = await service.DeleteByIdAsync(request.UserProfileId, cancellationToken: cancellationToken);
        return true;
    }
}