using Barber.Application.UserApp.Auth.Commands;
using Barber.Application.UserApp.Users.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Barber.Api.Controller;

[Route("api/[controller]")]
[ApiController]
public class AuthController(IMediator mediator) : ControllerBase
{
    [HttpPost("login")]
    public async ValueTask<IActionResult> Login([FromBody] LoginCommand loginCommand,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(loginCommand, cancellationToken);
        return Ok(result);
    }

    [HttpPost("loginByGoogle")]
    public async ValueTask<IActionResult> LoginByGoogle([FromBody] LoginByGoogleCommand loginByGoogleCommand,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(loginByGoogleCommand, cancellationToken);
        return Ok(result);
    }

    [HttpPost("register")]
    public async ValueTask<IActionResult> Register([FromBody] CreateUserCommand registerCommand,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(registerCommand, cancellationToken);
        return Ok(result);
    }

    [HttpPost("guest")]
    public async ValueTask<IActionResult> Guest([FromBody] GuestCommand guestCommand,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(guestCommand, cancellationToken);
        return Ok(result);
    }

    [HttpPost("SendEmailMessage")]
    public async ValueTask<IActionResult> SendEmailMessage([FromBody] SendEmailMessageCommand sendEmailCommand,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(sendEmailCommand, cancellationToken);
        return Ok(result);
    }

    [HttpPost("ConfirmEmail")]
    public async ValueTask<IActionResult> ConfirmEmail([FromBody] ConfirmEmailCommand confirmEmailCommand,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(confirmEmailCommand, cancellationToken);
        return Ok(result);
    }

    [HttpPost("LogOut")]
    public async ValueTask<IActionResult> ConfirmEmail([FromBody] LogOutCommand confirmEmailCommand,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(confirmEmailCommand, cancellationToken);
        return Ok(result);
    }

    [HttpPut("update/device")]
    public async ValueTask<IActionResult> UpdateDevice([FromBody] UpdateDeviceCommand updateDeviceCommand,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(updateDeviceCommand, cancellationToken);
        return Ok(result);
    }
}