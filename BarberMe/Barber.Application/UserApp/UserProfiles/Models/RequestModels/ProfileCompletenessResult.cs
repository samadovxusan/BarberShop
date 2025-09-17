namespace Barber.Application.UserApp.UserProfiles.Models.RequestModels;

public class ProfileCompletenessResult
{
    public int Completed { get; set; }
    public int Missing => 100 - Completed;

    public List<MissingBlock> MissingSections { get; set; } = new();

    public class MissingBlock
    {
        public string Name { get; set; } = string.Empty;
        public int Percentage { get; set; }
        public string Note { get; set; } = string.Empty;
    }
}
