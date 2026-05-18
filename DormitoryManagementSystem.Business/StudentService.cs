using DormitoryManagementSystem.DataAccess.Data;
using DormitoryManagementSystem.Model.DTOs;
using DormitoryManagementSystem.Model.Models;
using DormitoryManagementSystem.DataAccess.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DormitoryManagementSystem.Business;

public class StudentService : IStudentService
{
    private readonly ApplicationDbContext _context;
    private readonly IStudentRepository _studentRepository;
    private readonly UserManager<User> _userManager;

    public StudentService(
        ApplicationDbContext context,
        IStudentRepository studentRepository,
        UserManager<User> userManager)
    {
        _context = context;
        _studentRepository = studentRepository;
        _userManager = userManager;
    }

    public Task<List<Student>> GetAllStudentsAsync()
    {
        return _studentRepository.GetAllAsync();
    }

    public Task<Student?> GetByIdAsync(int id)
    {
        return _studentRepository.GetByIdAsync(id);
    }

    public Task<Student?> GetByUserIdAsync(int userId)
    {
        return _studentRepository.GetByUserIdAsync(userId);
    }

    public async Task<(bool Success, string Message)> UpdateProfileAsync(int userId, ProfileUpdateDto dto)
    {
        var student = await _studentRepository.GetByUserIdAsync(userId);
        if (student is null || student.User is null)
        {
            return (false, "Không tìm thấy hồ sơ sinh viên.");
        }

        student.FullName = dto.FullName.Trim();
        student.PhoneNumber = dto.PhoneNumber.Trim();
        student.DateOfBirth = dto.DateOfBirth;
        student.Gender = dto.Gender;
        student.Faculty = dto.Faculty.Trim();
        student.ClassName = dto.ClassName.Trim();
        student.CitizenId = dto.CitizenId?.Trim();
        student.Address = dto.Address?.Trim();
        student.EmergencyContactName = dto.EmergencyContactName?.Trim();
        student.EmergencyContactPhone = dto.EmergencyContactPhone?.Trim();
        student.UpdatedAt = DateTime.UtcNow;

        student.User.FullName = student.FullName;
        student.User.PhoneNumber = student.PhoneNumber;
        student.User.Address = student.Address;

        await _context.SaveChangesAsync();
        return (true, "Cập nhật hồ sơ thành công.");
    }

    public async Task<(bool Success, string Message)> UpdateStudentAsync(StudentFormDto dto)
    {
        var student = await _studentRepository.GetByIdAsync(dto.Id);
        if (student is null || student.User is null)
        {
            return (false, "Không tìm thấy sinh viên.");
        }

        if (await _context.Students.AnyAsync(x => x.StudentCode == dto.StudentCode && x.Id != dto.Id))
        {
            return (false, "Mã sinh viên đã tồn tại.");
        }

        student.StudentCode = dto.StudentCode.Trim();
        student.FullName = dto.FullName.Trim();
        student.PhoneNumber = dto.PhoneNumber.Trim();
        student.DateOfBirth = dto.DateOfBirth;
        student.Gender = dto.Gender;
        student.Faculty = dto.Faculty.Trim();
        student.ClassName = dto.ClassName.Trim();
        student.CitizenId = dto.CitizenId?.Trim();
        student.Address = dto.Address?.Trim();
        student.EmergencyContactName = dto.EmergencyContactName?.Trim();
        student.EmergencyContactPhone = dto.EmergencyContactPhone?.Trim();
        student.UpdatedAt = DateTime.UtcNow;

        student.User.FullName = student.FullName;
        student.User.PhoneNumber = student.PhoneNumber;
        student.User.Email = dto.Email;
        student.User.Address = student.Address;

        await _context.SaveChangesAsync();
        return (true, "Cập nhật sinh viên thành công.");
    }

    public async Task<(bool Success, string Message)> DeleteStudentAsync(int id)
    {
        var student = await _studentRepository.GetByIdAsync(id);
        if (student is null)
        {
            return (false, "Không tìm thấy sinh viên.");
        }

        var hasBusinessData =
            await _context.Contracts.AnyAsync(x => x.StudentId == id) ||
            await _context.Invoices.AnyAsync(x => x.StudentId == id) ||
            await _context.Payments.AnyAsync(x => x.StudentId == id) ||
            await _context.RoomTransferRequests.AnyAsync(x => x.StudentId == id) ||
            await _context.RepairRequests.AnyAsync(x => x.StudentId == id);

        if (hasBusinessData)
        {
            return (false, "Không thể xóa sinh viên đã phát sinh dữ liệu nghiệp vụ.");
        }

        _context.Students.Remove(student);
        await _context.SaveChangesAsync();

        if (student.UserId > 0)
        {
            var user = await _userManager.FindByIdAsync(student.UserId.ToString());
            if (user is not null)
            {
                await _userManager.DeleteAsync(user);
            }
        }

        return (true, "Xóa sinh viên thành công.");
    }
}

