using DormitoryManagementSystem.DataAccess.Data;
using DormitoryManagementSystem.Model.Models;
using Microsoft.EntityFrameworkCore;

namespace DormitoryManagementSystem.DataAccess.Repositories;

public class StudentRepository : IStudentRepository
{
    private readonly ApplicationDbContext _context;

    public StudentRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Student>> GetAllAsync()
    {
        return await _context.Students
            .Include(x => x.User)
            .Include(x => x.Contracts)
                .ThenInclude(x => x.Room)
            .OrderBy(x => x.StudentCode)
            .ToListAsync();
    }

    public async Task<Student?> GetByIdAsync(int id)
    {
        return await _context.Students
            .Include(x => x.User)
            .Include(x => x.Contracts)
                .ThenInclude(x => x.Room)
            .Include(x => x.Invoices)
                .ThenInclude(x => x.Payments)
            .Include(x => x.TransferRequests)
                .ThenInclude(x => x.DesiredRoom)
            .Include(x => x.RepairRequests)
                .ThenInclude(x => x.Room)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<Student?> GetByUserIdAsync(int userId)
    {
        return await _context.Students
            .Include(x => x.User)
            .Include(x => x.Contracts)
                .ThenInclude(x => x.Room)
            .Include(x => x.Invoices)
                .ThenInclude(x => x.Payments)
            .Include(x => x.TransferRequests)
                .ThenInclude(x => x.DesiredRoom)
            .Include(x => x.RepairRequests)
                .ThenInclude(x => x.Room)
            .FirstOrDefaultAsync(x => x.UserId == userId);
    }
}

