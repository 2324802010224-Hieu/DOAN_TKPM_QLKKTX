using System.ComponentModel.DataAnnotations;

namespace DormitoryManagementSystem.Model.DTOs;

public class AssignRoomDto
{
    [Required(ErrorMessage = "Vui lòng chọn sinh viên.")]
    [Display(Name = "Sinh viên")]
    public int StudentId { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn phòng.")]
    [Display(Name = "Phòng")]
    public int RoomId { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Ngày bắt đầu")]
    public DateTime StartDate { get; set; } = DateTime.Today;

    [Range(0, 999999999, ErrorMessage = "Tiền cọc phải lớn hơn hoặc bằng 0.")]
    [Display(Name = "Tiền cọc")]
    public decimal DepositAmount { get; set; }

    [StringLength(500, ErrorMessage = "Ghi chú không được vượt quá 500 ký tự.")]
    [Display(Name = "Ghi chú")]
    public string? Notes { get; set; }
}

