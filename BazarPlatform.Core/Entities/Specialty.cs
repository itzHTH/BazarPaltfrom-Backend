using BazarPlatform.Core.Common;

namespace BazarPlatform.Core.Entities;

public class Specialty : BaseEntity<Guid>
{
    public string Name { get; set; } =  string.Empty;

    public ICollection<Author> Authors { get; set; } = new List<Author>();
}