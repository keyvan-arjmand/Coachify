namespace FitaminCruler;

public class ExFitaDto
{
    public class ExerciseResponse
    {
        public List<WorkoutDto> Items { get; set; } = new();
        public int Total { get; set; }
    }
    public class WorkoutDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string EnName { get; set; }
        public string ArName { get; set; }
        public string Description { get; set; }
        public string ArDescription { get; set; }
        public string Url { get; set; }
        public int Gender { get; set; }
        public int LevelId { get; set; }
        public int Duration { get; set; }
        public bool HasEquipment { get; set; }
        public List<int> WorkoutGroupIds { get; set; }
        public List<EquipmentDto> Equipments { get; set; }
        public MediaDto Media { get; set; }
    }

    public class EquipmentDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class MediaDto
    {
        public string ImageThumbUrl { get; set; }
        public string ImageThumbFullUrl { get; set; }
        public string ImageCreatedAt { get; set; }
        public int ImageId { get; set; }
        public string ImageUrl { get; set; }
        public string ImageFullUrl { get; set; }
        public long ImageSize { get; set; }
    }

}