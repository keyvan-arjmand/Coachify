using System.ComponentModel.DataAnnotations.Schema;
using Domain.Common;
using Domain.Enums;

namespace Domain.Entities.Sports;

public class Exercise : BaseEntity
{
    public string FaName { get; set; } = "";
    public string EnName { get; set; } = "";
    public string FaDescription { get; set; } = "";
    public Level Level { get; set; }
    public Gender Gender { get; set; }
    public AgeGroup AgeGroup { get; set; }
    public int CategoryId { get; set; }
    [ForeignKey(nameof(CategoryId))] public Category Category { get; set; } = default!;
    public int MediaId { get; set; }
    [ForeignKey(nameof(MediaId))] public Media Media { get; set; } = default!;
    
    
    public ICollection<ExerciseEquipment> Equipments { get; set; } = [];
    public ICollection<ExType> ExTypes { get; set; } = [];
    public ICollection<ExFocus> ExFocus { get; set; } = [];
    public ICollection<ExMuscle> ExMuscle { get; set; } = [];
}