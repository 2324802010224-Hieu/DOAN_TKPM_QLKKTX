using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DormitoryManagementSystem.Model.Models.Enums;

namespace DormitoryManagementSystem.Model.Models;

public class Contract
{
    public int Id { get; set; }

    [Required]
    [StringLength(30)]
    public string ContractNumber { get; set; } = string.Empty;

    [Required]
    public int StudentId { get; set; }

    [Required]
    public int RoomId { get; set; }

    [DataType(DataType.Date)]
    public DateTime StartDate { get; set; } = DateTime.Today;

    [DataType(DataType.Date)]
    public DateTime? EndDate { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal DepositAmount { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal MonthlyPrice { get; set; }

    public ContractStatus Status { get; set; } = ContractStatus.Pending;

    public bool IsStudentInitiated { get; set; }

    [StringLength(500)]
    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public virtual Student? Student { get; set; }

    public virtual Room? Room { get; set; }

    public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
}

