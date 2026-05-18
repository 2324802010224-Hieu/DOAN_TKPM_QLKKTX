using System.ComponentModel.DataAnnotations;
using DormitoryManagementSystem.Model.Models.Enums;

namespace DormitoryManagementSystem.Model.DTOs;

public class StudentPaymentCreateDto : IValidatableObject
{
    [Required(ErrorMessage = "Không tìm thấy hóa đơn cần thanh toán.")]
    public int InvoiceId { get; set; }

    [Display(Name = "Phương thức thanh toán")]
    public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.Cash;

    [StringLength(50, ErrorMessage = "Mã giao dịch không được vượt quá 50 ký tự.")]
    [Display(Name = "Mã giao dịch")]
    public string? TransactionCode { get; set; }

    [StringLength(300, ErrorMessage = "Ghi chú không được vượt quá 300 ký tự.")]
    [Display(Name = "Ghi chú")]
    public string? Notes { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (PaymentMethod != PaymentMethod.Cash && string.IsNullOrWhiteSpace(TransactionCode))
        {
            yield return new ValidationResult(
                "Vui lòng nhập mã giao dịch khi chọn chuyển khoản hoặc thanh toán trực tuyến.",
                new[] { nameof(TransactionCode) });
        }
    }
}

