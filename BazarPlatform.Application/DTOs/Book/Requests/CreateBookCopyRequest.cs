namespace BazarPlatform.Application.DTOs.Book.Requests;

public class CreateBookCopyRequest
{
    public DateOnly Purchase { get; set; }
    public string CopyNumber { get; set; } = string.Empty;
    public string? Notes { get; set; }
}