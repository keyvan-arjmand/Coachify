using System.ComponentModel.DataAnnotations.Schema;
using Domain.Common;

namespace Domain.Entities.Sports;

public class ExFocus:BaseEntity
{
    public int ExperienceId { get; set; }
    public int FocusAreaId { get; set; }
    [ForeignKey(nameof(FocusAreaId))] public FocusArea FocusArea { get; set; } = default!;
}