using System.ComponentModel.DataAnnotations;

namespace DormitoryManagementSystem.Model.DTOs;

public class RoomTransferRequestCreateDto
{
    [Required(ErrorMessage = "Vui lòng chọn phòng muốn chuyển đến.")]
    [Display(Name = "Phòng muốn chuyển đến")]
    public int DesiredRoomId { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập lý do chuyển phòng.")]
    [StringLength(500, ErrorMessage = "Lý do không được vượt quá 500 ký tự.")]
    [Display(Name = "Lý do")]
    public string Reason { get; set; } = string.Empty;
}

