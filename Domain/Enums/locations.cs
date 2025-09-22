using System.ComponentModel.DataAnnotations;

namespace Domain.Enums;

public enum Locations
{
    [Display(Name = "باشگاه")]
    Gym = 1,

    [Display(Name = "خانه")]
    Home = 2
}