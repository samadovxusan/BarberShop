using Barber.Application.UserApp.UserProfiles.Common;
using Barber.Application.UserApp.UserProfiles.Queries;
using Barber.Application.UserApp.Users.Services;
using Barber.Infrastructure.Helpers;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Barber.Api.Controller;

[ApiController]
[Route("api/[controller]")]
public class UserProfileController(IMediator mediator, IUserService service)
    : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async ValueTask<IActionResult> Get([FromQuery] GelAllUserProfilesQueries queryOptions,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(queryOptions, cancellationToken);
        return Ok(result);
    }

    [HttpGet("by/{UserProfileId}")]
    [AllowAnonymous]
    public async ValueTask<IActionResult> GetUser([FromRoute] GetByIdUserProfileQueries queryOptions)
    {
        var result = await mediator.Send(queryOptions);
        return Ok(result);
    }

    [HttpGet("Me")]
    public async ValueTask<IActionResult> GetMe()
    {
        var userId = HttpContextHelper.UserId;
        var user = await service.Get(u => u.Id == userId)
            .Select(u => u.UserProfile).FirstOrDefaultAsync();
        return Ok(user);
    }


     [HttpGet("ProfileCompleteness{UserProfileId}")]
    public async ValueTask<IActionResult> Get([FromRoute] GetProfileCompletenessQuery queryOptions)
    {
        var result = await mediator.Send(queryOptions);
        return Ok(result);
    }

    [HttpGet("GetSubscription/{UserProfileId}")]
    public async ValueTask<IActionResult> GetUserSubscriptionStatus(
        [FromRoute] GetUserProfileSubscriptionQuery queryOptions)
    {
        var result = await mediator.Send(queryOptions);
        return Ok(result);
    }


    [HttpPost]
    public async ValueTask<IActionResult> Create([FromForm] CreateUserProfileCommand createUserCommand)
    {
        var result = await mediator.Send(createUserCommand);
        return Ok(result);
    }

    [HttpPut]
    public async ValueTask<IActionResult> Update([FromBody] UpdateUserProfileCommand updateUserCommand)
    {
        var result = await mediator.Send(updateUserCommand);
        return Ok(result);
    }


    [HttpDelete("{UserProfileId}")]
    public async ValueTask<IActionResult> Delete([FromRoute] DeleteUserProfileCommand deleteUserCommand)
    {
        var result = await mediator.Send(deleteUserCommand);
        return Ok(result);
    }
}