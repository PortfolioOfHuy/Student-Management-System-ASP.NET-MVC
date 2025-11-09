using System;
using System.Collections.Generic;

namespace StudentManagerForTHPT.DAL.Entities;

public partial class User
{
    public int UserID { get; set; }

    public string Username { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string? FullName { get; set; }

    public string? Role { get; set; }
}
