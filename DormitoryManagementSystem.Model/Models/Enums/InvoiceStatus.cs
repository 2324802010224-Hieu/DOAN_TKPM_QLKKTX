using System.ComponentModel.DataAnnotations;

namespace DormitoryManagementSystem.Model.Models.Enums;

public enum InvoiceStatus
{
    [Display(Name = "Chờ thanh toán")]
    Pending = 1,
    [Display(Name = "Đã thanh toán")]
    Paid = 2,
    [Display(Name = "Quá hạn")]
    Overdue = 3
}

