using System.ComponentModel.DataAnnotations;
using DormitoryManagementSystem.Model.Models.Enums;

namespace DormitoryManagementSystem.Model.DTOs;

public class RegisterDto
{
    [Required(ErrorMessage = "Vui lòng nhập họ tên.")]
    [StringLength(150)]
    [Display(Name = "Họ và tên")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập.")]
    [StringLength(50)]
    [Display(Name = "Tên đăng nhập")]
    public string UserName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập mã sinh viên.")]
    [StringLength(30)]
    [Display(Name = "Mã sinh viên")]
    public string StudentCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
    [Phone]
    [StringLength(20)]
    [Display(Name = "Số điện thoại")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập email.")]
    [EmailAddress]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập mật khẩu.")]
    [StringLength(100, MinimumLength = 6)]
    [DataType(DataType.Password)]
    [Display(Name = "Mật khẩu")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng xác nhận mật khẩu.")]
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Mật khẩu xác nhận không khớp.")]
    [Display(Name = "Xác nhận mật khẩu")]
    public string ConfirmPassword { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    [Display(Name = "Ngày sinh")]
    public DateTime DateOfBirth { get; set; } = DateTime.Today.AddYears(-18);

    [Display(Name = "Giới tính")]
    public Gender Gender { get; set; } = Gender.Male;

    [StringLength(100)]
    [Display(Name = "Khoa")]
    public string Faculty { get; set; } = string.Empty;

    [StringLength(50)]
    [Display(Name = "Lớp")]
    public string ClassName { get; set; } = string.Empty;

    [StringLength(250)]
    [Display(Name = "Địa chỉ")]
    public string? Address { get; set; }

    [StringLength(150)]
    [Display(Name = "Người liên hệ khẩn cấp")]
    public string? EmergencyContactName { get; set; }

    [StringLength(20)]
    [Display(Name = "SĐT liên hệ khẩn cấp")]
    public string? EmergencyContactPhone { get; set; }
}

