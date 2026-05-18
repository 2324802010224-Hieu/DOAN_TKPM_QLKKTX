using System.ComponentModel.DataAnnotations;
using DormitoryManagementSystem.Model.Models.Enums;

namespace DormitoryManagementSystem.Model.DTOs;

public class ReviewRepairRequestDto
{
    [Required(ErrorMessage = "Không tìm thấy yêu cầu cần xử lý.")]
    public int RequestId { get; set; }

    [Display(Name = "Trạng thái")]
    public RequestStatus NewStatus { get; set; } = RequestStatus.Completed;

    [StringLength(300, ErrorMessage = "Ghi chú quản trị không được vượt quá 300 ký tự.")]
    [Display(Name = "Ghi chú quản trị")]
    public string? AdminNote { get; set; }
}

