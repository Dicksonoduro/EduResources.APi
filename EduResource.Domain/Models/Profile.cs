namespace EduResource.Domain;

public class Profile
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string FullName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string PhoneNumber { get; set; }
    
    public DateTime DOB { get; set; }
    public string Address { get; set; }
    public string City { get; set; }
    public string User { get; set; }
    
}