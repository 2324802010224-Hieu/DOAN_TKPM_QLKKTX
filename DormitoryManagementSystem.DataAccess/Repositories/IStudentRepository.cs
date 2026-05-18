using DormitoryManagementSystem.Model.Models;

namespace DormitoryManagementSystem.DataAccess.Repositories;

public interface IStudentRepository
{
    Task<List<Student>> GetAllAsync();
    Task<Student?> GetByIdAsync(int id);
    Task<Student?> GetByUserIdAsync(int userId);
}

