using DormitoryManagementSystem.Model.Models;

namespace DormitoryManagementSystem.DataAccess.Repositories;

public interface IRequestRepository
{
    Task<List<RoomTransferRequest>> GetTransferRequestsAsync();
    Task<List<RoomTransferRequest>> GetTransferRequestsByStudentAsync(int studentId);
    Task<RoomTransferRequest?> GetTransferRequestByIdAsync(int id);
    Task<List<RoomReturnRequest>> GetReturnRequestsAsync();
    Task<List<RoomReturnRequest>> GetReturnRequestsByStudentAsync(int studentId);
    Task<RoomReturnRequest?> GetReturnRequestByIdAsync(int id);
    Task<List<RepairRequest>> GetRepairRequestsAsync();
    Task<List<RepairRequest>> GetRepairRequestsByStudentAsync(int studentId);
    Task<RepairRequest?> GetRepairRequestByIdAsync(int id);
}

