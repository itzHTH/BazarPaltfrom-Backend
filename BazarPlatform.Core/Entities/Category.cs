using BazarPlatform.Core.Common;

namespace BazarPlatform.Core.Entities;

public class Category : BaseEntity
{
    
    public string Title { get; set; }

    public ICollection<Book> Books { get; set; } = new List<Book>();

}