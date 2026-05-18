using System.ComponentModel.DataAnnotations;

namespace DormitoryManagementSystem.Model.DTOs;

public class ReviewTransferRequestDto
{
    [Required(ErrorMessage = "Không tìm thấy yêu cầu cần xử lý.")]
    public int RequestId { get; set; }

    [Display(Name = "Phê duyệt")]
    public bool IsApproved { get; set; }

    [StringLength(300, ErrorMessage = "Ghi chú quản trị không được vượt quá 300 ký tự.")]
    [Display(Name = "Ghi chú quản trị")]
    public string? AdminNote { get; set; }
}

