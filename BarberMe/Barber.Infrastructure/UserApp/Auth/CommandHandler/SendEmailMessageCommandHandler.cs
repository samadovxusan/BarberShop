// using Barber.Application.UserApp.Auth.Commands;
// using Barber.Application.UserApp.Auth.Services;
// using Barber.Domain.Common.Commands;
//
// namespace Barber.Infrastructure.UserApp.Auth.CommandHandler;
//
// public class SendEmailMessageCommandHandler(IAuthService authService) : ICommandHandler<SendEmailMessageCommand, bool>
// {
// 	public async Task<bool> Handle(SendEmailMessageCommand request, CancellationToken cancellationToken)
// 	{
// 		var result = await authService.SendEmailVerification(request.Email, default, cancellationToken);
// 		return result;
// 	}
// }

