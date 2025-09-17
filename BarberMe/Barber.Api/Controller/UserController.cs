using Barber.Application.UserApp.Users.Commands;
using Barber.Application.UserApp.Users.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Barber.Api.Controller;

[ApiController]
[Route("api/[controller]")]
public class UserController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async ValueTask<IActionResult> GetAll([FromQuery]GetAllUserQueries queryOptions, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(queryOptions, cancellationToken);
        return Ok(result);
    }

    [HttpGet("by/{id}")]
    public async ValueTask<IActionResult> GetById([FromRoute]GetByIdUserQueries queryOptions)
    {
        var result = await mediator.Send(queryOptions);
        return Ok(result);
    }

    [HttpPost]
    public async ValueTask<IActionResult> Create([FromBody]CreateUserCommand createUserCommand)
    {
        var result = await mediator.Send(createUserCommand);
        return Ok(result);
    }

    [HttpPut]
    public async ValueTask<IActionResult> Update([FromBody]UpdateUserCommand updateUserCommand)
    {
        var result = await mediator.Send(updateUserCommand);
        return Ok(result);
    }

    [HttpDelete("{Id}")]
    public async ValueTask<IActionResult> Delete([FromRoute]DeleteUserCommand deleteUserCommand)
    {
        var result = await mediator.Send(deleteUserCommand);
        return Ok(result);
    }
}