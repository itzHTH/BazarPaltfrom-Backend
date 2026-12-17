namespace BazarPlatfrom.Api.DTOs;

public class UploadIdFormRequest
{
    public IFormFile? IdFront { get; set; }
    public IFormFile? IdBack { get; set; }
}