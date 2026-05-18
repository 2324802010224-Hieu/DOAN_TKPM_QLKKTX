using DormitoryManagementSystem.Model.DTOs;

namespace DormitoryManagementSystem.Business;

public interface IDashboardService
{
    Task<DashboardViewModel> GetDashboardAsync();
}

