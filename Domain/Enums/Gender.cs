using System.ComponentModel.DataAnnotations;

namespace Domain.Enums;

public enum Gender
{
    [Display(Name = "نامشخص")] None = 0,
    [Display(Name = "مرد")] Man = 1,
    [Display(Name = "زن")] Woman = 2,
}