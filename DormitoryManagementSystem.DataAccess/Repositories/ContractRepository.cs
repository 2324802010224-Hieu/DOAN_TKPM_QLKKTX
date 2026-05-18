using DormitoryManagementSystem.DataAccess.Data;
using DormitoryManagementSystem.Model.Models;
using DormitoryManagementSystem.Model.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace DormitoryManagementSystem.DataAccess.Repositories;

public class ContractRepository : IContractRepository
{
    private readonly ApplicationDbContext _context;

    public ContractRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Contract>> GetAllAsync()
    {
        return await _context.Contracts
            .Include(x => x.Student)
                .ThenInclude(x => x!.User)
            .Include(x => x.Room)
            .Include(x => x.Invoices)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<Contract>> GetPendingAsync()
    {
        return await _context.Contracts
            .Include(x => x.Student)
                .ThenInclude(x => x!.User)
            .Include(x => x.Room)
            .Where(x => x.Status == ContractStatus.Pending)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();
    }

    public async Task<Contract?> GetByIdAsync(int id)
    {
        return await _context.Contracts
            .Include(x => x.Student)
                .ThenInclude(x => x!.User)
            .Include(x => x.Room)
            .Include(x => x.Invoices)
                .ThenInclude(x => x.Payments)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<Contract?> GetActiveByStudentIdAsync(int studentId)
    {
        return await _context.Contracts
            .Include(x => x.Room)
            .FirstOrDefaultAsync(x => x.StudentId == studentId && x.Status == ContractStatus.Active);
    }
}

