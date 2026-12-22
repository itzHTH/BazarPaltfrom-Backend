using BazarPlatform.Application.Common.Models;

namespace BazarPlatform.Application.DTOs.Book.Requests;

public class CreateBookRequest
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; } = string.Empty;
    public string? Isbn { get; set; } = string.Empty;
    public short? PublishYear { get; set; }
    public decimal Price { get; set; }
    public bool CanBorrow { get; set; }

    public List<Guid>? AuthorsId { get; set; } = [];
    public Guid CategoryId { get; set; }
    public Guid PublisherId { get; set; }
}