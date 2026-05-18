using System.ComponentModel.DataAnnotations;

namespace DormitoryManagementSystem.Model.Models.Enums;

public enum ContractStatus
{
    [Display(Name = "Chờ duyệt")]
    Pending = 1,
    [Display(Name = "Đang hiệu lực")]
    Active = 2,
    [Display(Name = "Hoàn tất")]
    Completed = 3,
    [Display(Name = "Đã hủy")]
    Cancelled = 4
}

