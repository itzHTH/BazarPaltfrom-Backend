using BazarPlatform.Application.Common;
using BazarPlatform.Core.Enums;

namespace BazarPlatform.Application.DTOs.Book.Requests;

public class UpdateBookCopyRequest
{
    public Optional<Guid?> BookId { get; set; }
    public Optional<BookCopyStatus?> Status { get; set; }
    public Optional<string?> CopyNumber { get; set; }
    public Optional<DateOnly?> Purchase { get; set; }
    public Optional<string?> Notes { get; set; }
}