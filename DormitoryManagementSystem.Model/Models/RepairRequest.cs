using System.ComponentModel.DataAnnotations;
using DormitoryManagementSystem.Model.Models.Enums;

namespace DormitoryManagementSystem.Model.Models;

public class RepairRequest
{
    public int Id { get; set; }

    [Required]
    public int StudentId { get; set; }

    [Required]
    public int RoomId { get; set; }

    [Required]
    [StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(500)]
    public string Description { get; set; } = string.Empty;

    public RepairPriority Priority { get; set; } = RepairPriority.Medium;

    public RequestStatus Status { get; set; } = RequestStatus.Pending;

    public DateTime RequestedAt { get; set; } = DateTime.UtcNow;

    public DateTime? ProcessedAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public int? ProcessedByUserId { get; set; }

    [StringLength(300)]
    public string? AdminNote { get; set; }

    public virtual Student? Student { get; set; }

    public virtual Room? Room { get; set; }

    public virtual User? ProcessedByUser { get; set; }
}

