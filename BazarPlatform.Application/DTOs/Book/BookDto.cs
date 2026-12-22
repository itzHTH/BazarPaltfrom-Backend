using BazarPlatform.Application.DTOs.Author;

namespace BazarPlatform.Application.DTOs.Book;

public class BookDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; } = string.Empty;
    public string? Isbn { get; set; } = string.Empty;
    public int? PublishYear { get; set; }
    public bool CanBorrow { get; set; }
    public string? CoverImgUrl  { get; set; } = string.Empty;
    public decimal Price { get; set; }

    public List<AuthorBriefDto> Authors { get; set; } = new List<AuthorBriefDto>();
    public Guid CategoryId { get; set; }
    public Guid PublisherId { get; set; }
}