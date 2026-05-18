using System.ComponentModel.DataAnnotations;

namespace DormitoryManagementSystem.Model.Models.Enums;

public enum PaymentMethod
{
    [Display(Name = "Tiền mặt")]
    Cash = 1,
    [Display(Name = "Chuyển khoản")]
    BankTransfer = 2,
    [Display(Name = "Thanh toán trực tuyến")]
    Online = 3
}

