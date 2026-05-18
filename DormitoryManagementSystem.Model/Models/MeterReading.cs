using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DormitoryManagementSystem.Model.Models;

public class MeterReading
{
    public int Id { get; set; }

    [Required]
    public int RoomId { get; set; }

    [Range(1, 12)]
    public int ReadingMonth { get; set; }

    [Range(2020, 2100)]
    public int ReadingYear { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal PreviousElectricNumber { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal CurrentElectricNumber { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal PreviousWaterNumber { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal CurrentWaterNumber { get; set; }

    public int? CreatedByUserId { get; set; }

    public DateTime RecordedAt { get; set; } = DateTime.UtcNow;

    [StringLength(300)]
    public string? Notes { get; set; }

    public virtual Room? Room { get; set; }

    public virtual User? CreatedByUser { get; set; }
}

