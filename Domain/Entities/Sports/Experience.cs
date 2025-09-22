using Domain.Common;

namespace Domain.Entities.Sports;

public class Experience : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public int Level { get; set; }
    public string Description { get; set; } = string.Empty;
}