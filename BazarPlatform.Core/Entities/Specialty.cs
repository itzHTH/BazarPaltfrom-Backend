using BazarPlatform.Core.Common;

namespace BazarPlatform.Core.Entities;

public class Specialty : BaseEntity
{
    public string Name { get; set; }

    public ICollection<Author> Authors { get; set; } = new List<Author>();
}