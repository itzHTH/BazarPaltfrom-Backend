namespace BazarPlatform.Application.DTOs.Author.Requests;

public class CreateAuthorRequest
{
    public string FirstName { get; set; } =  string.Empty;
    public string LastName { get; set; } =  string.Empty;
    public string? Bio { get; set; } 
    public Guid? SpecialtyId { get; set; } 
}