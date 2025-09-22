using System.ComponentModel.DataAnnotations.Schema;
using Domain.Common;

namespace Domain.Entities.Sports;

public class ExType:BaseEntity
{
    public int ExperienceId { get; set; }
    [ForeignKey(nameof(ExperienceId))] public Experience Experience { get; set; } = default!;
    public int ExerciseTypeId { get; set; }
    [ForeignKey(nameof(ExerciseTypeId))] public ExerciseType ExerciseType { get; set; } = default!;
}