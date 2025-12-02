using System.ComponentModel.DataAnnotations;

namespace EduResource.Domain;

public class User
{
    public int Id { get; set; }
    public string UserName { get; set; } = null!;
    [EmailAddress] [Required] public string Email { get; set; } = null!;
    public required string PasswordHash { get; set; }
    [Required] public string FirstName { get; set; } = null!;
    public string? OtherName { get; set; }
    [Required] public string SurName { get; set; } = null!;
    public bool IsActive { get; set; }
    public DateTime reateAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; }
    


}