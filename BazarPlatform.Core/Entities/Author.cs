using BazarPlatform.Core.Common;

namespace BazarPlatform.Core.Entities;

public class Author : BaseEntity<Guid>
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Bio { get; set; }
    
    public Guid? SpecialtyId { get; set; }
    public Specialty? Specialty { get; set; }
    
    public ICollection<BookAuthor> BookAuthors { get; set; } = new List<BookAuthor>();
    
}