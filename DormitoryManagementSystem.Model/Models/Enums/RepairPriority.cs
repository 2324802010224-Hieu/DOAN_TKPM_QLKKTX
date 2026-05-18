using System.ComponentModel.DataAnnotations;

namespace DormitoryManagementSystem.Model.Models.Enums;

public enum RepairPriority
{
    [Display(Name = "Thấp")]
    Low = 1,
    [Display(Name = "Trung bình")]
    Medium = 2,
    [Display(Name = "Cao")]
    High = 3
}

