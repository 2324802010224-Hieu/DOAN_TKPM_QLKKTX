using DormitoryManagementSystem.Model.Models;

namespace DormitoryManagementSystem.DataAccess.Repositories;

public interface IRoomRepository
{
    Task<List<Room>> GetAllAsync();
    Task<List<Room>> GetAvailableRoomsAsync();
    Task<Room?> GetByIdAsync(int id);
}

