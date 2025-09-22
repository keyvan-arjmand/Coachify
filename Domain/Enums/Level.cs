using System.ComponentModel.DataAnnotations;

namespace Domain.Enums;

public enum Level
{
    [Display(Name = "مبتدی")]
    Beginner = 1,

    [Display(Name = "متوسط")]
    Intermediate = 2,

    [Display(Name = "پیشرفته")]
    Advanced = 3
}