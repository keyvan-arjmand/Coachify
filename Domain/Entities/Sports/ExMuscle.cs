using System.ComponentModel.DataAnnotations.Schema;
using Domain.Common;

namespace Domain.Entities.Sports;

public class ExMuscle : BaseEntity
{
    public int ExperienceId { get; set; }
    public int MuscleId { get; set; }
    [ForeignKey(nameof(MuscleId))] public Muscle Muscle { get; set; } = default!;
}