using Domain.Common;

namespace Domain.Entities.Sports;

public class WorkoutGroup:BaseEntity
{
    public string Name { get; set; }=string.Empty;
    public int CategoryId { get; set; }
    public List<Tag> Tags { get; set; }
}