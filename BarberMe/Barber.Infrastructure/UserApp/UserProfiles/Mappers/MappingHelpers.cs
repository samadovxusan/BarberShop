namespace Barber.Infrastructure.UserApp.UserProfiles.Mappers;

public static class MappingHelpers
{
    public static int CalculateAge(DateTimeOffset birthDate)
    {
        //Console.WriteLine(birthDate);
        var today = DateTime.Today;
        var age = today.Year - birthDate.Year;
        if (birthDate.Date > today.AddYears(-age)) age--;
        return age;
    }
}