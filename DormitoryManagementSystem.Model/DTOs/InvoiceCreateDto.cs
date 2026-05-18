using System.ComponentModel.DataAnnotations;

namespace DormitoryManagementSystem.Model.DTOs;

public class InvoiceCreateDto
{
    [Required(ErrorMessage = "Vui lòng chọn hợp đồng.")]
    [Display(Name = "Hợp đồng")]
    public int ContractId { get; set; }

    [Range(1, 12, ErrorMessage = "Tháng phải nằm trong khoảng từ 1 đến 12.")]
    [Display(Name = "Tháng")]
    public int BillingMonth { get; set; }

    [Range(2020, 2100, ErrorMessage = "Năm không hợp lệ.")]
    [Display(Name = "Năm")]
    public int BillingYear { get; set; }

    [Range(0, 999999999, ErrorMessage = "Phí khác phải lớn hơn hoặc bằng 0.")]
    [Display(Name = "Phí khác")]
    public decimal OtherFee { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Hạn thanh toán")]
    public DateTime DueDate { get; set; } = DateTime.Today.AddDays(7);

    [StringLength(300, ErrorMessage = "Ghi chú không được vượt quá 300 ký tự.")]
    [Display(Name = "Ghi chú")]
    public string? Notes { get; set; }
}

