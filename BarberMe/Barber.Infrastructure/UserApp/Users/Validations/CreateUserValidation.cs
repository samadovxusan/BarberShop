using Barber.Application.Common.Settings;
using Barber.Application.UserApp.Users.Models.RequestModels;
using Barber.Domain.Enums;
using FluentValidation;
using Microsoft.Extensions.Options;

namespace Barber.Infrastructure.UserApp.Users.Validations;

public class CreateUserValidator : AbstractValidator<CreateUser>
{
    public CreateUserValidator(IOptions<ValidationSettings> validationSettings)
    {
        var settings = validationSettings.Value;

        RuleSet(EntityEvent.OnCreate.ToString(), () =>
        {
            RuleFor(x => x.UserName)
                .NotEmpty()
                .MinimumLength(3)
                .MaximumLength(64)
                .Matches(settings.NameRegexPattern)
                .WithMessage("UserName must match the required format.");

            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress();

            RuleFor(x => x.PasswordHash)
                .NotEmpty()
                .MinimumLength(settings.PasswordMinLength);

            RuleFor(x => x.PhoneNumber)
                .NotEmpty()
                .Matches(settings.PhoneNumberRegexPattern)
                .WithMessage("Phone number is not valid.");
        });

        RuleSet(EntityEvent.OnUpdate.ToString(), () =>
        {
            RuleFor(x => x.UserName)
                .NotEmpty()
                .MinimumLength(3)
                .MaximumLength(64)
                .Matches(settings.NameRegexPattern);

            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress();

            RuleFor(x => x.PasswordHash)
                .NotEmpty()
                .MinimumLength(settings.PasswordMinLength);

            RuleFor(x => x.PhoneNumber)
                .NotEmpty()
                .Matches(settings.PhoneNumberRegexPattern);
        });
    }
}