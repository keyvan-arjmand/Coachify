using System.ComponentModel.DataAnnotations;

namespace Domain.Enums;

public enum Equipment 
{
    [Display(Name = "کش")]
    Band = 1,

    [Display(Name = "دمبل")]
    Dumbbell = 2,

    [Display(Name = "ماشین")]
    Machine = 3,

    [Display(Name = "دستگاه سیم کش")]
    CableMachine = 4,

    [Display(Name = "هالتر")]
    Barbell = 5,

    [Display(Name = "نیمکت")]
    Bench = 6,

    [Display(Name = "بند TRX")]
    TRX = 7,

    [Display(Name = "فیزوبال")]
    PhysioBall = 8,

    [Display(Name = "وال بال")]
    WallBall = 9,

    [Display(Name = "فوم رول")]
    FoamRoll = 10,

    [Display(Name = "مدیسین بال")]
    MedicineBall = 11,

    [Display(Name = "بتل روپ")]
    BattleRope = 12,

    [Display(Name = "کتل بل")]
    Kettlebell = 13
}