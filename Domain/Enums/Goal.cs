using System.ComponentModel.DataAnnotations;

namespace Domain.Enums;

public enum Goal
{
    [Display(Name = "کاهش وزن")] WeightLoss = 1,

    [Display(Name = "افزایش وزن - عضله سازی")]
    MuscleGain = 2,

    [Display(Name = "تناسب اندام")] Fitness = 3,

    [Display(Name = "ورزش بعد از زایمان")] PostpartumExercise = 4,

    [Display(Name = "درمانی - اصلاحی")] Therapeutic = 5
}