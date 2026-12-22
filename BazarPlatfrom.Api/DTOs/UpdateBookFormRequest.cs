namespace BazarPlatfrom.Api.DTOs;

public class UpdateBookFormRequest
{
    public string? Title { get; set; }

    public string? Description { get; set; }

    public string? Isbn { get; set; }

    public short? PublishYear { get; set; }

    public decimal? Price { get; set; }
    
    public bool? CanBorrow { get; set; }

    public List<Guid>? AuthorId { get; set; }

    public Guid? CategoryId { get; set; }

    public Guid? PublisherId { get; set; }

    public IFormFile? CoverImgFile { get; set; }

    // Explicitly remove all authors
    public bool ClearAuthors { get; set; }
}