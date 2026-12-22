using BazarPlatform.Core.Enums;

namespace BazarPlatform.Application.DTOs.Book;

public class BookCopyDto
{
    public  Guid Id { get; set; }
    public Guid BookId { get; set; }
    public BookCopyStatus Status { get; set; }
    public string CopyNumber { get; set; } = string.Empty;
    public bool CanBorrow { get; set; }
    public DateOnly? Purchase { get; set; }
    public string? Notes { get; set; } = string.Empty;
}