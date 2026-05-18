using System.ComponentModel.DataAnnotations;
using DormitoryManagementSystem.Model.Models.Enums;

namespace DormitoryManagementSystem.Model.DTOs;

public class RoomFormDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập mã phòng.")]
    [StringLength(20, ErrorMessage = "Mã phòng không được vượt quá 20 ký tự.")]
    [Display(Name = "Mã phòng")]
    public string RoomCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập khu/tòa nhà.")]
    [StringLength(50, ErrorMessage = "Khu/tòa nhà không được vượt quá 50 ký tự.")]
    [Display(Name = "Khu/Building")]
    public string Building { get; set; } = string.Empty;

    [Range(1, 30, ErrorMessage = "Tầng phải nằm trong khoảng từ 1 đến 30.")]
    [Display(Name = "Tầng")]
    public int Floor { get; set; }

    [Range(1, 20, ErrorMessage = "Sức chứa phải nằm trong khoảng từ 1 đến 20.")]
    [Display(Name = "Sức chứa")]
    public int Capacity { get; set; }

    [Range(0, 20, ErrorMessage = "Số người hiện tại phải nằm trong khoảng từ 0 đến 20.")]
    [Display(Name = "Số người hiện tại")]
    public int CurrentOccupancy { get; set; }

    [Range(0, 999999999, ErrorMessage = "Giá phòng phải lớn hơn hoặc bằng 0.")]
    [Display(Name = "Giá phòng / tháng")]
    public decimal PricePerMonth { get; set; }

    [Range(0, 999999, ErrorMessage = "Đơn giá điện phải lớn hơn hoặc bằng 0.")]
    [Display(Name = "Đơn giá điện")]
    public decimal ElectricityPricePerUnit { get; set; }

    [Range(0, 999999, ErrorMessage = "Đơn giá nước phải lớn hơn hoặc bằng 0.")]
    [Display(Name = "Đơn giá nước")]
    public decimal WaterPricePerUnit { get; set; }

    [Display(Name = "Trạng thái")]
    public RoomStatus Status { get; set; } = RoomStatus.Available;

    [StringLength(500, ErrorMessage = "Mô tả không được vượt quá 500 ký tự.")]
    [Display(Name = "Mô tả")]
    public string? Description { get; set; }
}

