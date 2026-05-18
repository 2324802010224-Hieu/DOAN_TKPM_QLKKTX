using System.ComponentModel.DataAnnotations;

namespace DormitoryManagementSystem.Model.DTOs;

public class MeterReadingDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn phòng.")]
    [Display(Name = "Phòng")]
    public int RoomId { get; set; }

    [Range(1, 12, ErrorMessage = "Tháng phải nằm trong khoảng từ 1 đến 12.")]
    [Display(Name = "Tháng")]
    public int ReadingMonth { get; set; }

    [Range(2020, 2100, ErrorMessage = "Năm không hợp lệ.")]
    [Display(Name = "Năm")]
    public int ReadingYear { get; set; }

    [Range(0, 99999999, ErrorMessage = "Chỉ số điện cũ phải lớn hơn hoặc bằng 0.")]
    [Display(Name = "Điện cũ")]
    public decimal PreviousElectricNumber { get; set; }

    [Range(0, 99999999, ErrorMessage = "Chỉ số điện mới phải lớn hơn hoặc bằng 0.")]
    [Display(Name = "Điện mới")]
    public decimal CurrentElectricNumber { get; set; }

    [Range(0, 99999999, ErrorMessage = "Chỉ số nước cũ phải lớn hơn hoặc bằng 0.")]
    [Display(Name = "Nước cũ")]
    public decimal PreviousWaterNumber { get; set; }

    [Range(0, 99999999, ErrorMessage = "Chỉ số nước mới phải lớn hơn hoặc bằng 0.")]
    [Display(Name = "Nước mới")]
    public decimal CurrentWaterNumber { get; set; }

    [StringLength(300, ErrorMessage = "Ghi chú không được vượt quá 300 ký tự.")]
    [Display(Name = "Ghi chú")]
    public string? Notes { get; set; }
}

