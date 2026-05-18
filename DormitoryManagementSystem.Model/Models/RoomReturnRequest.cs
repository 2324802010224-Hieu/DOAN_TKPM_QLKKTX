using System.ComponentModel.DataAnnotations;
using DormitoryManagementSystem.Model.Models.Enums;

namespace DormitoryManagementSystem.Model.Models;

public class RoomReturnRequest
{
    public int Id { get; set; }

    [Required]
    public int StudentId { get; set; }

    [Required]
    public int ContractId { get; set; }

    [Required]
    public int RoomId { get; set; }

    [StringLength(500)]
    public string? Note { get; set; }

    public RequestStatus Status { get; set; } = RequestStatus.Pending;

    public DateTime RequestedAt { get; set; } = DateTime.UtcNow;

    public DateTime? ProcessedAt { get; set; }

    public int? ProcessedByUserId { get; set; }

    [StringLength(300)]
    public string? AdminNote { get; set; }

    public virtual Student? Student { get; set; }

    public virtual Contract? Contract { get; set; }

    public virtual Room? Room { get; set; }

    public virtual User? ProcessedByUser { get; set; }
}
