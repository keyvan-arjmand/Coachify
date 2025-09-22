using System.ComponentModel.DataAnnotations.Schema;
using Domain.Common;

namespace Domain.Entities.Sports;

public class WorkoutGroup:BaseEntity
{
    public string Name { get; set; }=string.Empty;
    public int CategoryId { get; set; }
    [ForeignKey(nameof(CategoryId))] public Category Category { get; set; } = default!;
    public ICollection<WorkoutTag> Tags { get; set; } = [];
}