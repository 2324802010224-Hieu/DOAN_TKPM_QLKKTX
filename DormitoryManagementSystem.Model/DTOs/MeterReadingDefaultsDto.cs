namespace DormitoryManagementSystem.Model.DTOs;

public class MeterReadingDefaultsDto
{
    public decimal PreviousElectricNumber { get; set; }

    public decimal PreviousWaterNumber { get; set; }

    public bool HasPreviousReading { get; set; }

    public bool HasReadingForSelectedPeriod { get; set; }

    public string PreviousReadingLabel { get; set; } = "Chưa có chỉ số trước đó. Hệ thống sẽ dùng mốc 0.";
}

