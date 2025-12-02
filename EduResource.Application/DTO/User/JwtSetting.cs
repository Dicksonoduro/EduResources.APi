namespace EduResource.Application.DTO;

public class JwtSetting
{
    public string Issuer { get; set; } = null!;
    public string Audience { get; set; } = null!;
    public string Key { get; set; } = null!;
    public int Expir4Minutes { get; set; }

}