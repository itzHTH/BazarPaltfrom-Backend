using BazarPlatform.Core.Common;
using BazarPlatform.Core.Enums;

namespace BazarPlatform.Core.Entities;

public class BookCopy : BaseEntity<Guid>
{
    public Guid BookId { get; set; }
    public Book Book { get; set; } = null!;
    
    public string CopyNumber { get; set; } = string.Empty;
    public BookCopyStatus Status { get; set; } = BookCopyStatus.Available;
    public DateOnly? PurchaseDate { get; set; }
    public string? Note { get; set; }
    
    public ICollection<Borrowing> Borrowings { get; set; } = new List<Borrowing>();
}