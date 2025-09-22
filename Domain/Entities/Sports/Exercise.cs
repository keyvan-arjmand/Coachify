using Domain.Common;
using Domain.Enums;

namespace Domain.Entities.Sports;

public class Exercise:BaseEntity
{
    public string Name { get; set; } = "";
    public string EnName { get; set; } = "";
    public string? ArName { get; set; }
    public string Description { get; set; } = "";
    public string? ArDescription { get; set; }
    public string? Url { get; set; }
    public int Gender { get; set; }
    public int? LevelId { get; set; }
    public string? Level { get; set; } // در GET by ID بعضی‌جا level رشته است
    public int Duration { get; set; }
    public bool HasEquipment { get; set; }
    public List<int> WorkoutGroupIds { get; set; } = new();
    public List<Equipment> Equipments { get; set; } = new();
    public List<string> Muscles { get; set; } = new(); // GET by ID
    public List<string> WorkoutGroups { get; set; } = new(); // GET by ID
}