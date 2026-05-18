using DormitoryManagementSystem.Model.Models;

namespace DormitoryManagementSystem.DataAccess.Repositories;

public interface IContractRepository
{
    Task<List<Contract>> GetAllAsync();
    Task<List<Contract>> GetPendingAsync();
    Task<Contract?> GetByIdAsync(int id);
    Task<Contract?> GetActiveByStudentIdAsync(int studentId);
}

