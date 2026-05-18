using System.ComponentModel.DataAnnotations;
using DormitoryManagementSystem.Model.Models.Enums;

namespace DormitoryManagementSystem.Model.Models;

public class Student
{
    public int Id { get; set; }

    [Required]
    public int UserId { get; set; }

    [Required]
    [StringLength(30)]
    public string StudentCode { get; set; } = string.Empty;

    [Required]
    [StringLength(150)]
    public string FullName { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    public DateTime DateOfBirth { get; set; } = DateTime.Today.AddYears(-18);

    public Gender Gender { get; set; } = Gender.Male;

    [Required]
    [Phone]
    [StringLength(20)]
    public string PhoneNumber { get; set; } = string.Empty;

    [StringLength(100)]
    public string Faculty { get; set; } = string.Empty;

    [StringLength(50)]
    public string ClassName { get; set; } = string.Empty;

    [StringLength(20)]
    public string? CitizenId { get; set; }

    [StringLength(250)]
    public string? Address { get; set; }

    [StringLength(150)]
    public string? EmergencyContactName { get; set; }

    [StringLength(20)]
    public string? EmergencyContactPhone { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public virtual User? User { get; set; }

    public virtual ICollection<Contract> Contracts { get; set; } = new List<Contract>();

    public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

    public virtual ICollection<RoomTransferRequest> TransferRequests { get; set; } = new List<RoomTransferRequest>();

    public virtual ICollection<RoomReturnRequest> ReturnRequests { get; set; } = new List<RoomReturnRequest>();

    public virtual ICollection<RepairRequest> RepairRequests { get; set; } = new List<RepairRequest>();
}

