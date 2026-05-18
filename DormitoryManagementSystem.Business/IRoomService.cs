using DormitoryManagementSystem.Model.DTOs;
using DormitoryManagementSystem.Model.Models;

namespace DormitoryManagementSystem.Business;

public interface IRoomService
{
    Task<List<Room>> GetAllRoomsAsync();
    Task<List<Room>> GetAvailableRoomsAsync();
    Task<Room?> GetByIdAsync(int id);
    Task<(bool Success, string Message)> CreateAsync(RoomFormDto dto);
    Task<(bool Success, string Message)> UpdateAsync(RoomFormDto dto);
    Task<(bool Success, string Message)> DeleteAsync(int id);
}

