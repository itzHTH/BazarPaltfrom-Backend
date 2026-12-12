using BazarPlatform.Core.Common;

namespace BazarPlatform.Core.Entities;

public class Category : BaseEntity<Guid>
{
    
    public string Title { get; set; } =  String.Empty;

    public ICollection<Book> Books { get; set; } = new List<Book>();

}