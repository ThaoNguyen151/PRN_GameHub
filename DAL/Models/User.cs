using System;
using System.Collections.Generic;

namespace DAL.Models;

public partial class User
{
    public int UserId { get; set; }

    public string Email { get; set; } = null!;

    public string? Role { get; set; }

    public string PasswordHash { get; set; } = null!;

    public DateTime JoinDate { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? LastLoginDate { get; set; }

    public string? ProfilePictureUrl { get; set; }

    public virtual Developer? Developer { get; set; }

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

    public virtual Player? Player { get; set; }
}
