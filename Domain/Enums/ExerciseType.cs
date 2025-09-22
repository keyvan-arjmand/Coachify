using System.ComponentModel.DataAnnotations;

namespace Domain.Enums;

public enum ExerciseType
{
    [Display(Name = "هوازی")]
    Cardio = 1,

    [Display(Name = "استقامتی")]
    Endurance = 2,

    [Display(Name = "قدرتی")]
    Strength = 3,

    [Display(Name = "کششی")]
    Stretching = 4,

    [Display(Name = "فانکشنال")]
    Functional = 5,

    [Display(Name = "پلایومتریک")]
    Plyometric = 6
}