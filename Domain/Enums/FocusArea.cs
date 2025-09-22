using System.ComponentModel.DataAnnotations;

namespace Domain.Enums;

public enum FocusArea
{
    [Display(Name = "بالاتنه")]
    UpperBody = 1,

    [Display(Name = "میان تنه")]
    MidBody = 2,

    [Display(Name = "پایین تنه")]
    LowerBody = 3,

    [Display(Name = "کل بدن")]
    FullBody = 4
}