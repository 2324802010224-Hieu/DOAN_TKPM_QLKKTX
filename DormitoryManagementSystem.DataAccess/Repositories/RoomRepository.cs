using DormitoryManagementSystem.DataAccess.Data;
using DormitoryManagementSystem.Model.Models;
using DormitoryManagementSystem.Model.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace DormitoryManagementSystem.DataAccess.Repositories;

public class RoomRepository : IRoomRepository
{
    private readonly ApplicationDbContext _context;

    public RoomRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Room>> GetAllAsync()
    {
        return await _context.Rooms
            .Include(x => x.Contracts)
            .OrderBy(x => x.Building)
            .ThenBy(x => x.RoomCode)
            .ToListAsync();
    }

    public async Task<List<Room>> GetAvailableRoomsAsync()
    {
        return await _context.Rooms
            .Where(x => x.Status != RoomStatus.Maintenance && x.CurrentOccupancy < x.Capacity)
            .OrderBy(x => x.Building)
            .ThenBy(x => x.RoomCode)
            .ToListAsync();
    }

    public async Task<Room?> GetByIdAsync(int id)
    {
        return await _context.Rooms
            .Include(x => x.Contracts)
                .ThenInclude(x => x.Student)
                    .ThenInclude(x => x!.User)
            .Include(x => x.MeterReadings)
            .FirstOrDefaultAsync(x => x.Id == id);
    }
}

