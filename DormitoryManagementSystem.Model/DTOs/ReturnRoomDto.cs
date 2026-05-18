using System.ComponentModel.DataAnnotations;

namespace DormitoryManagementSystem.Model.DTOs;

public class ReturnRoomDto
{
    [Required]
    public int ContractId { get; set; }

    [Display(Name = "Ghi chú bàn giao / lý do trả phòng")]
    [StringLength(500, ErrorMessage = "Ghi chú không được vượt quá 500 ký tự.")]
    public string? Note { get; set; }
}
