using DormitoryManagementSystem.Model.Models;
using DormitoryManagementSystem.Model.Models.Enums;

namespace DormitoryManagementSystem.Model.DTOs;

public class StudentMyRoomViewModel
{
    public Contract? ActiveContract { get; set; }

    public List<Room> AvailableRooms { get; set; } = new();

    public ReturnRoomViewModel? ReturnRoom { get; set; }

    public List<RoomReturnRequest> ReturnRequests { get; set; } = new();

    public bool HasPendingReturnRequest => ReturnRequests.Any(x => x.Status == RequestStatus.Pending);
}
