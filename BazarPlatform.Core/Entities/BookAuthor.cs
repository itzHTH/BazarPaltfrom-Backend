using BazarPlatform.Core.Common;

namespace BazarPlatform.Core.Entities;

public class BookAuthor : BaseEntity<Guid>
{
    public Guid BookId { get; set; }
    public Book Book { get; set; } = null!;
    
    public Guid AuthorId { get; set; }
    public Author Author { get; set; } = null!;
}