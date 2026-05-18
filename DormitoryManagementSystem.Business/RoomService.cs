using DormitoryManagementSystem.DataAccess.Data;
using DormitoryManagementSystem.Model.DTOs;
using DormitoryManagementSystem.Model.Models;
using DormitoryManagementSystem.Model.Models.Enums;
using DormitoryManagementSystem.DataAccess.Repositories;
using Microsoft.EntityFrameworkCore;

namespace DormitoryManagementSystem.Business;

public class RoomService : IRoomService
{
    private readonly ApplicationDbContext _context;
    private readonly IRoomRepository _roomRepository;

    public RoomService(ApplicationDbContext context, IRoomRepository roomRepository)
    {
        _context = context;
        _roomRepository = roomRepository;
    }

    public Task<List<Room>> GetAllRoomsAsync()
    {
        return _roomRepository.GetAllAsync();
    }

    public Task<List<Room>> GetAvailableRoomsAsync()
    {
        return _roomRepository.GetAvailableRoomsAsync();
    }

    public Task<Room?> GetByIdAsync(int id)
    {
        return _roomRepository.GetByIdAsync(id);
    }

    public async Task<(bool Success, string Message)> CreateAsync(RoomFormDto dto)
    {
        if (await _context.Rooms.AnyAsync(x => x.RoomCode == dto.RoomCode))
        {
            return (false, "Mã phòng đã tồn tại.");
        }

        if (dto.CurrentOccupancy > dto.Capacity)
        {
            return (false, "Số người hiện tại không được lớn hơn sức chứa.");
        }

        var room = new Room
        {
            RoomCode = dto.RoomCode.Trim(),
            Building = dto.Building.Trim(),
            Floor = dto.Floor,
            Capacity = dto.Capacity,
            CurrentOccupancy = dto.CurrentOccupancy,
            PricePerMonth = dto.PricePerMonth,
            ElectricityPricePerUnit = dto.ElectricityPricePerUnit,
            WaterPricePerUnit = dto.WaterPricePerUnit,
            Status = dto.Status,
            Description = dto.Description
        };

        RefreshRoomStatus(room);

        _context.Rooms.Add(room);
        await _context.SaveChangesAsync();
        return (true, "Thêm phòng mới thành công.");
    }

    public async Task<(bool Success, string Message)> UpdateAsync(RoomFormDto dto)
    {
        var room = await _context.Rooms.FindAsync(dto.Id);
        if (room is null)
        {
            return (false, "Không tìm thấy phòng.");
        }

        if (await _context.Rooms.AnyAsync(x => x.RoomCode == dto.RoomCode && x.Id != dto.Id))
        {
            return (false, "Mã phòng đã tồn tại.");
        }

        if (dto.CurrentOccupancy > dto.Capacity)
        {
            return (false, "Số người hiện tại không được lớn hơn sức chứa.");
        }

        room.RoomCode = dto.RoomCode.Trim();
        room.Building = dto.Building.Trim();
        room.Floor = dto.Floor;
        room.Capacity = dto.Capacity;
        room.CurrentOccupancy = dto.CurrentOccupancy;
        room.PricePerMonth = dto.PricePerMonth;
        room.ElectricityPricePerUnit = dto.ElectricityPricePerUnit;
        room.WaterPricePerUnit = dto.WaterPricePerUnit;
        room.Status = dto.Status;
        room.Description = dto.Description;
        room.UpdatedAt = DateTime.UtcNow;

        RefreshRoomStatus(room);

        await _context.SaveChangesAsync();
        return (true, "Cập nhật phòng thành công.");
    }

    public async Task<(bool Success, string Message)> DeleteAsync(int id)
    {
        var room = await _context.Rooms.FindAsync(id);
        if (room is null)
        {
            return (false, "Không tìm thấy phòng.");
        }

        var hasRelatedContracts = await _context.Contracts.AnyAsync(x => x.RoomId == id);
        var hasInvoices = await _context.Invoices.AnyAsync(x => x.RoomId == id);
        var hasRequests = await _context.RepairRequests.AnyAsync(x => x.RoomId == id);

        if (hasRelatedContracts || hasInvoices || hasRequests)
        {
            return (false, "Không thể xóa phòng đã phát sinh dữ liệu nghiệp vụ.");
        }

        _context.Rooms.Remove(room);
        await _context.SaveChangesAsync();
        return (true, "Xóa phòng thành công.");
    }

    private static void RefreshRoomStatus(Room room)
    {
        if (room.Status == RoomStatus.Maintenance)
        {
            return;
        }

        room.Status = room.CurrentOccupancy >= room.Capacity ? RoomStatus.Full : RoomStatus.Available;
    }
}

