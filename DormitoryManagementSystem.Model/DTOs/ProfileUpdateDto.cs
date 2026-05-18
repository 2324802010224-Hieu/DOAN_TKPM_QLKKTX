using System.ComponentModel.DataAnnotations;
using DormitoryManagementSystem.Model.Models.Enums;

namespace DormitoryManagementSystem.Model.DTOs;

public class ProfileUpdateDto
{
    public int StudentId { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập họ và tên.")]
    [StringLength(150, ErrorMessage = "Họ và tên không được vượt quá 150 ký tự.")]
    [Display(Name = "Họ và tên")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
    [Phone(ErrorMessage = "Số điện thoại không hợp lệ.")]
    [StringLength(20, ErrorMessage = "Số điện thoại không được vượt quá 20 ký tự.")]
    [Display(Name = "Số điện thoại")]
    public string PhoneNumber { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    [Display(Name = "Ngày sinh")]
    public DateTime DateOfBirth { get; set; }

    [Display(Name = "Giới tính")]
    public Gender Gender { get; set; }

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

    [StringLength(150, ErrorMessage = "Tên người liên hệ khẩn cấp không được vượt quá 150 ký tự.")]
    [Display(Name = "Người liên hệ khẩn cấp")]
    public string? EmergencyContactName { get; set; }

    [StringLength(20, ErrorMessage = "Số điện thoại khẩn cấp không được vượt quá 20 ký tự.")]
    [Display(Name = "SĐT khẩn cấp")]
    public string? EmergencyContactPhone { get; set; }
}

