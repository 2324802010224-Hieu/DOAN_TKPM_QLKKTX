using DormitoryManagementSystem.Model.Models;

namespace DormitoryManagementSystem.Model.DTOs;

public class DashboardViewModel
{
    public int TotalRooms { get; set; }
    public int AvailableRooms { get; set; }
    public int FullRooms { get; set; }
    public int MaintenanceRooms { get; set; }
    public int TotalStudents { get; set; }
    public int ActiveContracts { get; set; }
    public int PendingInvoices { get; set; }
    public int PendingTransferRequests { get; set; }
    public int PendingReturnRequests { get; set; }
    public int PendingRepairRequests { get; set; }
    public decimal RevenueThisMonth { get; set; }
    public decimal RevenueThisYear { get; set; }
    public decimal OccupancyRate { get; set; }
    public List<Invoice> RecentInvoices { get; set; } = new();
    public List<RoomTransferRequest> RecentTransferRequests { get; set; } = new();
    public List<RepairRequest> RecentRepairRequests { get; set; } = new();
}

