using System.ComponentModel.DataAnnotations;

namespace DormitoryManagementSystem.Model.Models.Enums;

public enum RoomStatus
{
    [Display(Name = "Còn trống")]
    Available = 1,
    [Display(Name = "Đã đầy")]
    Full = 2,
    [Display(Name = "Bảo trì")]
    Maintenance = 3
}

