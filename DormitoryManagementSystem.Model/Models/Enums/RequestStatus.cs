using System.ComponentModel.DataAnnotations;

namespace DormitoryManagementSystem.Model.Models.Enums;

public enum RequestStatus
{
    [Display(Name = "Chờ duyệt")]
    Pending = 1,
    [Display(Name = "Đã duyệt")]
    Approved = 2,
    [Display(Name = "Từ chối")]
    Rejected = 3,
    [Display(Name = "Hoàn tất")]
    Completed = 4
}

