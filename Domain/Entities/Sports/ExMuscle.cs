using System.ComponentModel.DataAnnotations.Schema;
using Domain.Common;

namespace Domain.Entities.Sports;

public class ExMuscle : BaseEntity
{
    public int ExperienceId { get; set; }
    [ForeignKey(nameof(ExperienceId))] public Experience Experience { get; set; } = default!;
    public int MuscleId { get; set; }
    [ForeignKey(nameof(MuscleId))] public Muscle Muscle { get; set; } = default!;
}