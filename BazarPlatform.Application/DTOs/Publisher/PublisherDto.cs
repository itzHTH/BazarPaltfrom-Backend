namespace BazarPlatform.Application.DTOs.Publisher;

public class PublisherDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? ImgUrl { get; set; }
}