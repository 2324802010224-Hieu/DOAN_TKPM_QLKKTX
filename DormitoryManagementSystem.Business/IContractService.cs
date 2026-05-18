using DormitoryManagementSystem.Model.DTOs;
using DormitoryManagementSystem.Model.Models;

namespace DormitoryManagementSystem.Business;

public interface IContractService
{
    Task<List<Contract>> GetAllContractsAsync();
    Task<List<Contract>> GetPendingContractsAsync();
    Task<Contract?> GetByIdAsync(int id);
    Task<Contract?> GetActiveContractByUserIdAsync(int userId);
    Task<(bool Success, string Message)> AssignStudentToRoomAsync(AssignRoomDto dto);
    Task<(bool Success, string Message)> RegisterRoomAsync(int userId, StudentRoomRegistrationDto dto);
    Task<(bool Success, string Message)> ApprovePendingContractAsync(int contractId, string? note);
    Task<ReturnRoomViewModel?> GetReturnRoomViewModelAsync(int contractId);
    Task<(bool Success, string Message)> ReturnRoomAsync(ReturnRoomDto dto);
}

