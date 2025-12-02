namespace EduResource.Application.DTO;

public class ApiResponse
{
    public string Message { get; set; } = "";
  //  public T? Data { get; set; }
    public required int StatusCode { get; set; }
}

