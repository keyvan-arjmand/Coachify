using Domain.Common;
using Domain.Enums;

namespace Domain.Entities.Sports;

public class Category:BaseEntity
{
    public string Name { get; set; }=string.Empty;
    public string ClientSideName { get; set; }=string.Empty;
    public Locations Location { get; set; }
    public int Order { get; set; }
    public ICollection<WorkoutGroup> WorkoutGroups { get; set; } = [];
}