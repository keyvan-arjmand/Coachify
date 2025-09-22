using System.ComponentModel.DataAnnotations.Schema;
using Domain.Common;

namespace Domain.Entities.Sports;

public class Muscle : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public int MuscleGroupId { get; set; }
}