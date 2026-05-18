using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DormitoryManagementSystem.Model.Models.Enums;

namespace DormitoryManagementSystem.Model.Models;

public class Invoice
{
    public int Id { get; set; }

    [Required]
    [StringLength(30)]
    public string InvoiceNumber { get; set; } = string.Empty;

    [Required]
    public int ContractId { get; set; }

    [Required]
    public int RoomId { get; set; }

    [Required]
    public int StudentId { get; set; }

    [Range(1, 12)]
    public int BillingMonth { get; set; }

    [Range(2020, 2100)]
    public int BillingYear { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal RoomFee { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal ElectricityFee { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal WaterFee { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal OtherFee { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalAmount { get; set; }

    public InvoiceStatus Status { get; set; } = InvoiceStatus.Pending;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [DataType(DataType.Date)]
    public DateTime DueDate { get; set; } = DateTime.Today.AddDays(10);

    public DateTime? PaidAt { get; set; }

    [StringLength(300)]
    public string? Notes { get; set; }

    public virtual Contract? Contract { get; set; }

    public virtual Room? Room { get; set; }

    public virtual Student? Student { get; set; }

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
}

