using DormitoryManagementSystem.Model.DTOs;
using DormitoryManagementSystem.Model.Models;

namespace DormitoryManagementSystem.Business;

public interface IRequestService
{
    Task<List<RoomTransferRequest>> GetTransferRequestsAsync();
    Task<List<RoomTransferRequest>> GetTransferRequestsByUserAsync(int userId);
    Task<List<RoomReturnRequest>> GetReturnRequestsAsync();
    Task<List<RoomReturnRequest>> GetReturnRequestsByUserAsync(int userId);
    Task<List<RepairRequest>> GetRepairRequestsAsync();
    Task<List<RepairRequest>> GetRepairRequestsByUserAsync(int userId);
    Task<(bool Success, string Message)> CreateReturnRequestAsync(int userId, ReturnRoomDto dto);
    Task<(bool Success, string Message)> ReviewReturnRequestAsync(ReviewReturnRequestDto dto, int adminUserId);
    Task<(bool Success, string Message)> CreateTransferRequestAsync(int userId, RoomTransferRequestCreateDto dto);
    Task<(bool Success, string Message)> ReviewTransferRequestAsync(ReviewTransferRequestDto dto, int adminUserId);
    Task<(bool Success, string Message)> CreateRepairRequestAsync(int userId, RepairRequestCreateDto dto);
    Task<(bool Success, string Message)> ReviewRepairRequestAsync(ReviewRepairRequestDto dto, int adminUserId);
}

