using System.ComponentModel.DataAnnotations;
using Barber.Application.UserApp.Auth.Models.RequestModels;
using Barber.Domain.Common.Commands;

namespace Barber.Application.UserApp.Auth.Commands;

public class ConfirmEmailCommand : ICommand<ResponseAuth>
{
    [EmailAddress] public required string Email { get; set; }
    public required int Code { get; set; }
    public string DeviceId { get; set; } = string.Empty;
}