using DormitoryManagementSystem.DataAccess.Data;
using DormitoryManagementSystem.Model.DTOs;
using DormitoryManagementSystem.Model.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace DormitoryManagementSystem.Business;

public class DashboardService : IDashboardService
{
    private readonly ApplicationDbContext _context;

    public DashboardService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardViewModel> GetDashboardAsync()
    {
        var now = DateTime.Today;
        var currentMonth = now.Month;
        var currentYear = now.Year;

        var totalCapacity = await _context.Rooms.SumAsync(x => x.Capacity);
        var totalOccupancy = await _context.Rooms.SumAsync(x => x.CurrentOccupancy);

        return new DashboardViewModel
        {
            TotalRooms = await _context.Rooms.CountAsync(),
            AvailableRooms = await _context.Rooms.CountAsync(x => x.Status == RoomStatus.Available),
            FullRooms = await _context.Rooms.CountAsync(x => x.Status == RoomStatus.Full),
            MaintenanceRooms = await _context.Rooms.CountAsync(x => x.Status == RoomStatus.Maintenance),
            TotalStudents = await _context.Students.CountAsync(),
            ActiveContracts = await _context.Contracts.CountAsync(x => x.Status == ContractStatus.Active),
            PendingInvoices = await _context.Invoices.CountAsync(x => x.Status == InvoiceStatus.Pending),
            PendingTransferRequests = await _context.RoomTransferRequests.CountAsync(x => x.Status == RequestStatus.Pending),
            PendingReturnRequests = await _context.RoomReturnRequests.CountAsync(x => x.Status == RequestStatus.Pending),
            PendingRepairRequests = await _context.RepairRequests.CountAsync(x => x.Status == RequestStatus.Pending),
            RevenueThisMonth = await _context.Payments
                .Where(x => x.IsConfirmed && x.PaymentDate.Month == currentMonth && x.PaymentDate.Year == currentYear)
                .SumAsync(x => (decimal?)x.Amount) ?? 0,
            RevenueThisYear = await _context.Payments
                .Where(x => x.IsConfirmed && x.PaymentDate.Year == currentYear)
                .SumAsync(x => (decimal?)x.Amount) ?? 0,
            OccupancyRate = totalCapacity == 0 ? 0 : Math.Round((decimal)totalOccupancy / totalCapacity * 100, 2),
            RecentInvoices = await _context.Invoices
                .Include(x => x.Student)
                    .ThenInclude(x => x!.User)
                .Include(x => x.Room)
                .OrderByDescending(x => x.CreatedAt)
                .Take(5)
                .ToListAsync(),
            RecentTransferRequests = await _context.RoomTransferRequests
                .Include(x => x.Student)
                    .ThenInclude(x => x!.User)
                .Include(x => x.CurrentRoom)
                .Include(x => x.DesiredRoom)
                .OrderByDescending(x => x.RequestedAt)
                .Take(5)
                .ToListAsync(),
            RecentRepairRequests = await _context.RepairRequests
                .Include(x => x.Student)
                    .ThenInclude(x => x!.User)
                .Include(x => x.Room)
                .OrderByDescending(x => x.RequestedAt)
                .Take(5)
                .ToListAsync()
        };
    }
}

