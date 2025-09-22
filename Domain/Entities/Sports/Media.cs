using Domain.Common;

namespace Domain.Entities.Sports;

public class Media:BaseEntity
{
    public string ImageThumbUrl { get; set; } = "";
    public string ImageThumbFullUrl { get; set; } = "";
    public string ImageCreatedAt { get; set; } = "";
    public int ImageId { get; set; }
    public string ImageUrl { get; set; } = "";
    public string ImageFullUrl { get; set; } = "";
    public long ImageSize { get; set; }
    public string? TutorialUrl { get; set; }
    public string? TutorialFullUrl { get; set; }
    public string? TutorialCreatedAt { get; set; }
    public int? TutorialId { get; set; }
    public long? TutorialSize { get; set; }
    public string? VideoUrl { get; set; }
    public string? VideoFullUrl { get; set; }
    public string? VideoCreatedAt { get; set; }
    public int? VideoId { get; set; }
    public long? VideoSize { get; set; }
}