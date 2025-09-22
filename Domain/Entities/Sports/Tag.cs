using System.ComponentModel.DataAnnotations.Schema;
using Domain.Common;

namespace Domain.Entities.Sports;

public class Tag : BaseEntity
{
    public int WorkoutGroupId { get; set; }
    [ForeignKey(nameof(WorkoutGroupId))] public WorkoutGroup WorkoutGroup { get; set; } = default!;
    public string Name { get; set; } = string.Empty;
    public int Order { get; set; }
    public DateTime Created { get; set; }
    public DateTime Updated { get; set; }
}