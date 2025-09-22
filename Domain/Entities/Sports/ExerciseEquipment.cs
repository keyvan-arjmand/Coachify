using System.ComponentModel.DataAnnotations.Schema;
using Domain.Common;

namespace Domain.Entities.Sports;

public class ExerciseEquipment : BaseEntity
{
    public int ExperienceId { get; set; }
    [ForeignKey(nameof(ExperienceId))] public Experience Experience { get; set; } = default!;
    public int EquipmentId { get; set; }
    [ForeignKey(nameof(EquipmentId))] public Equipment Equipment { get; set; } = default!;
}