using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DormitoryManagementSystem.Model.Models.Enums;

namespace DormitoryManagementSystem.Model.Models;

public class Room
{
    public int Id { get; set; }

    [Required]
    [StringLength(20)]
    public string RoomCode { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string Building { get; set; } = string.Empty;

    [Range(1, 30)]
    public int Floor { get; set; }

    [Range(1, 20)]
    public int Capacity { get; set; }

    [Range(0, 20)]
    public int CurrentOccupancy { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal PricePerMonth { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal ElectricityPricePerUnit { get; set; } = 3500;

    [Column(TypeName = "decimal(18,2)")]
    public decimal WaterPricePerUnit { get; set; } = 15000;

    public RoomStatus Status { get; set; } = RoomStatus.Available;

    [StringLength(500)]
    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<Contract> Contracts { get; set; } = new List<Contract>();

    public virtual ICollection<MeterReading> MeterReadings { get; set; } = new List<MeterReading>();

    public virtual ICollection<RepairRequest> RepairRequests { get; set; } = new List<RepairRequest>();
}

