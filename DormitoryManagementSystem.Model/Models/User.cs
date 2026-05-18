using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace DormitoryManagementSystem.Model.Models;

public class User : IdentityUser<int>
{
    [Required]
    [StringLength(150)]
    public string FullName { get; set; } = string.Empty;

    [StringLength(250)]
    public string? Address { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? LastLoginAt { get; set; }

    public virtual Student? Student { get; set; }
}

