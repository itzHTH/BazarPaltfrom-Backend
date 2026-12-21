namespace BazarPlatform.Application.DTOs.Author;

public class AuthorDto
{
    public  Guid Id { get; set; }
    public  string FirstName { get; set; } = string.Empty;
    public  string LastName { get; set; } =  string.Empty;
    public  string? Bio { get; set; }
    public Guid? SpecialtyId { get; set; }
}