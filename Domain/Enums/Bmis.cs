using System.ComponentModel.DataAnnotations;

namespace Domain.Enums;

public enum Bmis
{
    [Display(Name = "زیر 18")]
    Under18 = 1,

    [Display(Name = "از 18 تا 24.9")]
    From18To24_9 = 2,

    [Display(Name = "از 25 تا 29.9")]
    From25To29_9 = 3,

    [Display(Name = "30 و بالاتر")]
    Above30 = 4
}