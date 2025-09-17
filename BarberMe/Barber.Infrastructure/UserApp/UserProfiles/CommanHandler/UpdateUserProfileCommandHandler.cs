using Barber.Application.UserApp.UserProfiles.Common;
using Barber.Application.UserApp.UserProfiles.Service;
using Barber.Domain.Common.Commands;

namespace Barber.Infrastructure.UserApp.UserProfiles.CommanHandler;

public class UpdateUserProfileCommandHandler(IUserProfileService service)
    : ICommandHandler<UpdateUserProfileCommand, bool>
{
    public async Task<bool> Handle(UpdateUserProfileCommand request, CancellationToken cancellationToken)
    {
        var result = await service.UpdateAsync(request.UpdateUserProfile, cancellationToken: cancellationToken);
        return true;
    }
}