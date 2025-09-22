namespace Application.Dtos.ExtractSports;

public class ExerciseSportResponse
{
    public class ExerciseResponse
    {
        public List<ExerciseDto> Items { get; set; } = new();
        public int Total { get; set; }
    }

    public class ExerciseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public List<TagDto> Tags { get; set; } = new();
        public List<MuscleDto> Muscles { get; set; } = new();
        public List<FocusAreaDto> FocusAreas { get; set; } = new();
        public List<EquipmentDto> Equipments { get; set; } = new();
        public MediaDto Media { get; set; } = new();
    }

    public class TagDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
    }

    public class MuscleDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
    }

    public class FocusAreaDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
    }

    public class EquipmentDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
    }

    public class MediaDto
    {
        public string ImageThumbUrl { get; set; } = "";
        public string ImageUrl { get; set; } = "";
        public string? VideoUrl { get; set; }
    }
}