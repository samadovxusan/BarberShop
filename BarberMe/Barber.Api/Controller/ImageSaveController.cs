using Barber.Application.Images.Command;
using Barber.Application.Images.Queries;
using Barber.Domain.Imagies;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Barber.Api.Controller;

[Controller]
[Route("api/[controller]")]
public class ImageSaveController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    public async ValueTask<bool> SaveImageWorking([FromForm] SaveImageCommand command)
    {
        var result = await mediator.Send(command);
        return result;
    }

    [HttpGet]
    public async Task<ICollection<Images>> GetWorkingByBarberId(GetImagesByBarberIdQueries request)
    {
        var result = await mediator.Send(request);
        return result;
    }
}