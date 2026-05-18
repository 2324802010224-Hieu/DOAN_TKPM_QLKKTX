using System.ComponentModel.DataAnnotations;
using DormitoryManagementSystem.Model.Models.Enums;

namespace DormitoryManagementSystem.Model.DTOs;

public class StudentFormDto
{
    public int Id { get; set; }

    public int UserId { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập mã sinh viên.")]
    [StringLength(30, ErrorMessage = "Mã sinh viên không được vượt quá 30 ký tự.")]
    [Display(Name = "Mã sinh viên")]
    public string StudentCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập họ và tên.")]
    [StringLength(150, ErrorMessage = "Họ và tên không được vượt quá 150 ký tự.")]
    [Display(Name = "Họ và tên")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
    [Phone(ErrorMessage = "Số điện thoại không hợp lệ.")]
    [StringLength(20, ErrorMessage = "Số điện thoại không được vượt quá 20 ký tự.")]
    [Display(Name = "Số điện thoại")]
    public string PhoneNumber { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
    [Display(Name = "Email")]
    public string? Email { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Ngày sinh")]
    public DateTime DateOfBirth { get; set; } = DateTime.Today.AddYears(-18);

    [Display(Name = "Giới tính")]
    public Gender Gender { get; set; } = Gender.Male;

    [StringLength(100, ErrorMessage = "Khoa không được vượt quá 100 ký tự.")]
    [Display(Name = "Khoa")]
    public string Faculty { get; set; } = string.Empty;

    [StringLength(50, ErrorMessage = "Lớp không được vượt quá 50 ký tự.")]
    [Display(Name = "Lớp")]
    public string ClassName { get; set; } = string.Empty;

    [StringLength(20, ErrorMessage = "CCCD/CMND không được vượt quá 20 ký tự.")]
    [Display(Name = "CCCD/CMND")]
    public string? CitizenId { get; set; }

    [StringLength(250, ErrorMessage = "Địa chỉ không được vượt quá 250 ký tự.")]
    [Display(Name = "Địa chỉ")]
    public string? Address { get; set; }

    [StringLength(150, ErrorMessage = "Tên liên hệ khẩn cấp không được vượt quá 150 ký tự.")]
    [Display(Name = "Liên hệ khẩn cấp")]
    public string? EmergencyContactName { get; set; }

    [StringLength(20, ErrorMessage = "Số điện thoại khẩn cấp không được vượt quá 20 ký tự.")]
    [Display(Name = "SĐT khẩn cấp")]
    public string? EmergencyContactPhone { get; set; }
}

