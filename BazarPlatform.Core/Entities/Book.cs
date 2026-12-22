using BazarPlatform.Core.Common;

namespace BazarPlatform.Core.Entities;

public class Book : BaseEntity<Guid>
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; } = string.Empty;
    public short? PublishYear { get; set; }
    public string? ISBN { get; set; }
    public string? CoverImgUrl { get; set; }
    public decimal Price { get; set; }
    
    public bool CanBorrow { get; set; } = true;
    
    // Foreign Keys
    public Guid PublisherId { get; set; }
    public Publisher Publisher { get; set; } = null!;
    
    public Guid CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    
    // Navigation Properties
    public ICollection<BookAuthor> BookAuthors { get; set; } = new List<BookAuthor>();
    public ICollection<BookCopy> Copies { get; set; } = new List<BookCopy>();
}