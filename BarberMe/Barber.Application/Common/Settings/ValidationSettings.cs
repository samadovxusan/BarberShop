namespace Barber.Application.Common.Settings;

public record ValidationSettings
{
    public string NameRegexPattern { get; init; } = default!;
    
    public string EmailRegexPattern { get; init; } = default!;
    public int PasswordMinLength { get; init; } = default!;
    public string PhoneNumberRegexPattern { get; init; } = default!;
    public string PasswordRegexPattern { get; init; } = default!;
}