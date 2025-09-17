using Barber.Application.Common.Settings;
using Barber.Application.UserApp.UserProfiles.Models.RequestModels;
using Barber.Domain.Enums;
using FluentValidation;
using Microsoft.Extensions.Options;

namespace Barber.Infrastructure.UserApp.UserProfiles.Validations;

public class UserProfileValidation : AbstractValidator<CreateUserProfile>
{
    public UserProfileValidation(IOptions<ValidationSettings> settingsOptions)
    {
        var settings = settingsOptions.Value;

        RuleSet(EntityEvent.OnCreate.ToString(), () =>
        {
            RuleFor(x => x.Fullname)
                .NotEmpty().WithMessage("Fullname is required.")
                .MaximumLength(100)
                .Matches(settings.NameRegexPattern).WithMessage("Fullname contains invalid characters.");

            RuleFor(x => x.DateOfBirth)
                .NotEmpty()
                .LessThan(DateTime.Today).WithMessage("Date of birth must be in the past.");
        });
        RuleSet(EntityEvent.OnUpdate.ToString(), () =>
        {
            RuleFor(x => x.Fullname)
                .NotEmpty().WithMessage("Fullname is required.")
                .MaximumLength(100)
                .Matches(settings.NameRegexPattern).WithMessage("Fullname contains invalid characters.");

            RuleFor(x => x.DateOfBirth)
                .NotEmpty()
                .LessThan(DateTime.Today).WithMessage("Date of birth must be in the past.");
        });
    }
}