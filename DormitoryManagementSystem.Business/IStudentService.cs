using DormitoryManagementSystem.Model.DTOs;
using DormitoryManagementSystem.Model.Models;

namespace DormitoryManagementSystem.Business;

public interface IStudentService
{
    Task<List<Student>> GetAllStudentsAsync();
    Task<Student?> GetByIdAsync(int id);
    Task<Student?> GetByUserIdAsync(int userId);
    Task<(bool Success, string Message)> UpdateProfileAsync(int userId, ProfileUpdateDto dto);
    Task<(bool Success, string Message)> UpdateStudentAsync(StudentFormDto dto);
    Task<(bool Success, string Message)> DeleteStudentAsync(int id);
}

