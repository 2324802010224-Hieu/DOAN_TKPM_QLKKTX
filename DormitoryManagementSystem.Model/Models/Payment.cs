using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DormitoryManagementSystem.Model.Models.Enums;

namespace DormitoryManagementSystem.Model.Models;

public class Payment
{
    public int Id { get; set; }

    [Required]
    public int InvoiceId { get; set; }

    [Required]
    public int StudentId { get; set; }

    public DateTime PaymentDate { get; set; } = DateTime.UtcNow;

    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.Cash;

    [StringLength(50)]
    public string? TransactionCode { get; set; }

    public bool IsConfirmed { get; set; }

    public int? ConfirmedByUserId { get; set; }

    [StringLength(300)]
    public string? Notes { get; set; }

    public virtual Invoice? Invoice { get; set; }

    public virtual Student? Student { get; set; }

    public virtual User? ConfirmedByUser { get; set; }
}

