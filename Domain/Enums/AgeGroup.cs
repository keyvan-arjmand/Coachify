using System.ComponentModel.DataAnnotations;

namespace Domain.Enums;

public enum AgeGroup
{
    [Display(Name = "زیر 15 سال")]
    Under15 = 5,

    [Display(Name = "از 15 تا 25 سال")]
    From15To25 = 6,

    [Display(Name = "از 25 تا 40 سال")]
    From25To40 = 7,

    [Display(Name = "از 40 تا 65 سال")]
    From40To65 = 8,

    [Display(Name = "بالای 65 سال")]
    Above65 = 9
}