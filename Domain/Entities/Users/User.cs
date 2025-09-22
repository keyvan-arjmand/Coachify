using Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace Domain.Entities.Users;

public class User : IdentityUser<int>
{
    public string? Name { get; set; }
    public string? Family { get; set; }
    public Gender Gender { get; set; }
    public DateTime BirthDate { get; set; }
    
}