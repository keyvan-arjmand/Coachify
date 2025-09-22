using Domain.Common;

namespace Domain.Entities.Sports;

public class MuscleGroup : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public ICollection<Muscle> Muscles { get; set; } = [];
}