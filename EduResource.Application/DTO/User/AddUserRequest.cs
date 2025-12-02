using System.ComponentModel.DataAnnotations;

namespace EduResource.Application.DTO;

public class AddUserRequest
{
    [Required, MaxLength(50)]
    public string UserName { get; set; } = null!;

    [Required, MaxLength(50), DataType(DataType.EmailAddress)]
    public string Email { get; set; } = null!;

    [Required, MaxLength(50), DataType(DataType.Password)]
    public string Password { get; set; } = null!;

    [Required] public string FirstName { get; set; } = null!;
    public string? OtherNames { get; set; }
    [Required]
    public string SurName { get; set; } = null!;

}