using DormitoryManagementSystem.DataAccess.Data;
using DormitoryManagementSystem.Model.Models;
using Microsoft.EntityFrameworkCore;

namespace DormitoryManagementSystem.DataAccess.Repositories;

public class InvoiceRepository : IInvoiceRepository
{
    private readonly ApplicationDbContext _context;

    public InvoiceRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Invoice>> GetAllAsync()
    {
        return await _context.Invoices
            .Include(x => x.Student)
                .ThenInclude(x => x!.User)
            .Include(x => x.Room)
            .Include(x => x.Contract)
            .Include(x => x.Payments)
            .OrderByDescending(x => x.BillingYear)
            .ThenByDescending(x => x.BillingMonth)
            .ToListAsync();
    }

    public async Task<List<Invoice>> GetByStudentIdAsync(int studentId)
    {
        return await _context.Invoices
            .Include(x => x.Room)
            .Include(x => x.Payments)
            .Where(x => x.StudentId == studentId)
            .OrderByDescending(x => x.BillingYear)
            .ThenByDescending(x => x.BillingMonth)
            .ToListAsync();
    }

    public async Task<Invoice?> GetByIdAsync(int id)
    {
        return await _context.Invoices
            .Include(x => x.Student)
                .ThenInclude(x => x!.User)
            .Include(x => x.Room)
            .Include(x => x.Contract)
            .Include(x => x.Payments)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<bool> ExistsForContractMonthAsync(int contractId, int month, int year)
    {
        return await _context.Invoices.AnyAsync(x => x.ContractId == contractId && x.BillingMonth == month && x.BillingYear == year);
    }
}

