using System.ComponentModel.DataAnnotations.Schema;
using Domain.Common;

namespace Domain.Entities.Sports;

public class WorkoutTag : BaseEntity
{
    public int WorkoutGroupId { get; set; }
    [ForeignKey(nameof(WorkoutGroupId))] public WorkoutGroup WorkoutGroup { get; set; } = default!;
    public int TagId { get; set; }
    [ForeignKey(nameof(TagId))] public Tag Tag { get; set; } = default!;
}