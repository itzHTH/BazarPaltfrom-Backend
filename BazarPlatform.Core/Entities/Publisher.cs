using BazarPlatform.Core.Common;

namespace BazarPlatform.Core.Entities;

public class Publisher : BaseEntity<Guid>
{
    public string Name { get; set; } =  string.Empty;
    public string? ImgUrl { get; set; }
    
    public ICollection<Book> Books { get; set; } = new List<Book>();
}