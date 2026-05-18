using DormitoryManagementSystem.Model.Models;

namespace DormitoryManagementSystem.DataAccess.Repositories;

public interface IInvoiceRepository
{
    Task<List<Invoice>> GetAllAsync();
    Task<List<Invoice>> GetByStudentIdAsync(int studentId);
    Task<Invoice?> GetByIdAsync(int id);
    Task<bool> ExistsForContractMonthAsync(int contractId, int month, int year);
}

