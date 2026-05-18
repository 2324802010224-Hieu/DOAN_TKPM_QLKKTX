using System.ComponentModel.DataAnnotations;
using DormitoryManagementSystem.Model.Models.Enums;

namespace DormitoryManagementSystem.Model.Models;

public class RoomTransferRequest
{
    public int Id { get; set; }

    [Required]
    public int StudentId { get; set; }

    public int? CurrentRoomId { get; set; }

    public int? DesiredRoomId { get; set; }

    [Required]
    [StringLength(500)]
    public string Reason { get; set; } = string.Empty;

    public RequestStatus Status { get; set; } = RequestStatus.Pending;

    public DateTime RequestedAt { get; set; } = DateTime.UtcNow;

    public DateTime? ProcessedAt { get; set; }

    public int? ProcessedByUserId { get; set; }

    [StringLength(300)]
    public string? AdminNote { get; set; }

    public virtual Student? Student { get; set; }

    public virtual Room? CurrentRoom { get; set; }

    public virtual Room? DesiredRoom { get; set; }

    public virtual User? ProcessedByUser { get; set; }
}

