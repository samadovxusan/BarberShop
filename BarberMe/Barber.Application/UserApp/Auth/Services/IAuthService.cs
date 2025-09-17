using Barber.Application.UserApp.Auth.Commands;
using Barber.Application.UserApp.Auth.Models.RequestModels;
using Barber.Domain.Common.Commands;
using Barber.Domain.Users;

namespace Barber.Application.UserApp.Auth.Services;

public interface IAuthService
{
    ValueTask<ResponseAuth> LoginAsync(Login user, CommandOptions commandOptions = default,
        CancellationToken cancellationToken = default);

    ValueTask<bool> LogOutAsync(string deviceId, CommandOptions commandOptions = default,
        CancellationToken cancellationToken = default);

    ValueTask<ResponseAuth> LoginByGoogleAsync(LoginByGoogleCommand user, CommandOptions commandOptions = default,
        CancellationToken cancellationToken = default);

    ValueTask<string> LoginByTelegramAsync(Clint user, CommandOptions commandOptions = default,
        CancellationToken cancellationToken = default);

    ValueTask<string> LoginAsGuest(string deviceId, string deviceToken, CommandOptions commandOptions = default,
        CancellationToken cancellationToken = default);

    ValueTask<bool> UpdateDeviceToken(string deviceId, string deviceToken, CommandOptions commandOptions = default,
        CancellationToken cancellationToken = default);


    // ValueTask<bool> SendEmailVerification(string email, CommandOptions commandOptions = default,
    //     CancellationToken cancellationToken = default);
    //
    // ValueTask<ResponseAuth> ConfirmEmail(string email, int code, string deviceId,
    //     CommandOptions commandOptions = default,
    //     CancellationToken cancellationToken = default);
}