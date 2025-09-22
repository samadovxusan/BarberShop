using Barber.Domain.Common.Entities;
using Barber.Domain.Users;

namespace Barber.Domain.Imagies;

public class Images : AuditableEntity
{
    public Guid BarberId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string ImagePath { get; set; } = String.Empty;
    public Guid UserProfileId { get; set; }
    public UserProfile UserProfile { get; set; } = null!;
}