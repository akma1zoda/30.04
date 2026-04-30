using System;

namespace Domain.Models;

public class User
{
    public int UserId { get; set; }
    public string UserName { get; set; }
    public string Email { get; set; }
    public string FullName { get; set; }
    public DateOnly RegistrationDate { get; set; }
}
