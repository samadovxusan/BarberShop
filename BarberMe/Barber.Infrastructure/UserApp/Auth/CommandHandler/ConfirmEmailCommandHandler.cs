// using Barber.Application.UserApp.Auth.Commands;
// using Barber.Application.UserApp.Auth.Models.RequestModels;
// using Barber.Application.UserApp.Auth.Services;
// using Barber.Domain.Common.Commands;
//
// namespace Barber.Infrastructure.UserApp.Auth.CommandHandler;
//
// public class ConfirmEmailCommandHandler(IAuthService authService) : ICommandHandler<ConfirmEmailCommand, ResponseAuth>
// {
//     public async Task<ResponseAuth> Handle(ConfirmEmailCommand request, CancellationToken cancellationToken)
//     {
//         var result = await authService.ConfirmEmail(request.Email, request.Code, request.DeviceId,
//             cancellationToken: cancellationToken);
//         return result;
//     }
// }

