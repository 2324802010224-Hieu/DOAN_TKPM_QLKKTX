using DormitoryManagementSystem.DataAccess.Data;
using DormitoryManagementSystem.Model.Models;
using Microsoft.EntityFrameworkCore;

namespace DormitoryManagementSystem.DataAccess.Repositories;

public class RequestRepository : IRequestRepository
{
    private readonly ApplicationDbContext _context;

    public RequestRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<RoomTransferRequest>> GetTransferRequestsAsync()
    {
        return await _context.RoomTransferRequests
            .Include(x => x.Student)
                .ThenInclude(x => x!.User)
            .Include(x => x.CurrentRoom)
            .Include(x => x.DesiredRoom)
            .Include(x => x.ProcessedByUser)
            .OrderByDescending(x => x.RequestedAt)
            .ToListAsync();
    }

    public async Task<List<RoomTransferRequest>> GetTransferRequestsByStudentAsync(int studentId)
    {
        return await _context.RoomTransferRequests
            .Include(x => x.CurrentRoom)
            .Include(x => x.DesiredRoom)
            .Include(x => x.ProcessedByUser)
            .Where(x => x.StudentId == studentId)
            .OrderByDescending(x => x.RequestedAt)
            .ToListAsync();
    }

    public async Task<RoomTransferRequest?> GetTransferRequestByIdAsync(int id)
    {
        return await _context.RoomTransferRequests
            .Include(x => x.Student)
                .ThenInclude(x => x!.User)
            .Include(x => x.CurrentRoom)
            .Include(x => x.DesiredRoom)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<List<RoomReturnRequest>> GetReturnRequestsAsync()
    {
        return await _context.RoomReturnRequests
            .Include(x => x.Student)
                .ThenInclude(x => x!.User)
            .Include(x => x.Contract)
            .Include(x => x.Room)
            .Include(x => x.ProcessedByUser)
            .OrderByDescending(x => x.RequestedAt)
            .ToListAsync();
    }

    public async Task<List<RoomReturnRequest>> GetReturnRequestsByStudentAsync(int studentId)
    {
        return await _context.RoomReturnRequests
            .Include(x => x.Contract)
            .Include(x => x.Room)
            .Include(x => x.ProcessedByUser)
            .Where(x => x.StudentId == studentId)
            .OrderByDescending(x => x.RequestedAt)
            .ToListAsync();
    }

    public async Task<RoomReturnRequest?> GetReturnRequestByIdAsync(int id)
    {
        return await _context.RoomReturnRequests
            .Include(x => x.Student)
                .ThenInclude(x => x!.User)
            .Include(x => x.Contract)
                .ThenInclude(x => x!.Room)
            .Include(x => x.Room)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<List<RepairRequest>> GetRepairRequestsAsync()
    {
        return await _context.RepairRequests
            .Include(x => x.Student)
                .ThenInclude(x => x!.User)
            .Include(x => x.Room)
            .Include(x => x.ProcessedByUser)
            .OrderByDescending(x => x.RequestedAt)
            .ToListAsync();
    }

    public async Task<List<RepairRequest>> GetRepairRequestsByStudentAsync(int studentId)
    {
        return await _context.RepairRequests
            .Include(x => x.Room)
            .Include(x => x.ProcessedByUser)
            .Where(x => x.StudentId == studentId)
            .OrderByDescending(x => x.RequestedAt)
            .ToListAsync();
    }

    public async Task<RepairRequest?> GetRepairRequestByIdAsync(int id)
    {
        return await _context.RepairRequests
            .Include(x => x.Student)
                .ThenInclude(x => x!.User)
            .Include(x => x.Room)
            .FirstOrDefaultAsync(x => x.Id == id);
    }
}

