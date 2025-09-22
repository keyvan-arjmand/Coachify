using System.ComponentModel.DataAnnotations.Schema;
using Domain.Common;

namespace Domain.Entities.Sports;

public class ExType:BaseEntity
{
    public int ExperienceId { get; set; }
    public int ExerciseTypeId { get; set; }
    [ForeignKey(nameof(ExerciseTypeId))] public ExerciseType ExerciseType { get; set; } = default!;
}