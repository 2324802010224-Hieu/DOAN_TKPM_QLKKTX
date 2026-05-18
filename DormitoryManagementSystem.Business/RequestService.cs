using DormitoryManagementSystem.DataAccess.Data;
using DormitoryManagementSystem.Model.DTOs;
using DormitoryManagementSystem.Model.Models;
using DormitoryManagementSystem.Model.Models.Enums;
using DormitoryManagementSystem.DataAccess.Repositories;
using Microsoft.EntityFrameworkCore;

namespace DormitoryManagementSystem.Business;

public class RequestService : IRequestService
{
    private readonly ApplicationDbContext _context;
    private readonly IRequestRepository _requestRepository;
    private readonly IStudentRepository _studentRepository;
    private readonly IContractRepository _contractRepository;
    private readonly IContractService _contractService;

    public RequestService(
        ApplicationDbContext context,
        IRequestRepository requestRepository,
        IStudentRepository studentRepository,
        IContractRepository contractRepository,
        IContractService contractService)
    {
        _context = context;
        _requestRepository = requestRepository;
        _studentRepository = studentRepository;
        _contractRepository = contractRepository;
        _contractService = contractService;
    }

    public Task<List<RoomTransferRequest>> GetTransferRequestsAsync()
    {
        return _requestRepository.GetTransferRequestsAsync();
    }

    public async Task<List<RoomTransferRequest>> GetTransferRequestsByUserAsync(int userId)
    {
        var student = await _studentRepository.GetByUserIdAsync(userId);
        return student is null ? new List<RoomTransferRequest>() : await _requestRepository.GetTransferRequestsByStudentAsync(student.Id);
    }

    public Task<List<RoomReturnRequest>> GetReturnRequestsAsync()
    {
        return _requestRepository.GetReturnRequestsAsync();
    }

    public async Task<List<RoomReturnRequest>> GetReturnRequestsByUserAsync(int userId)
    {
        var student = await _studentRepository.GetByUserIdAsync(userId);
        return student is null ? new List<RoomReturnRequest>() : await _requestRepository.GetReturnRequestsByStudentAsync(student.Id);
    }

    public Task<List<RepairRequest>> GetRepairRequestsAsync()
    {
        return _requestRepository.GetRepairRequestsAsync();
    }

    public async Task<List<RepairRequest>> GetRepairRequestsByUserAsync(int userId)
    {
        var student = await _studentRepository.GetByUserIdAsync(userId);
        return student is null ? new List<RepairRequest>() : await _requestRepository.GetRepairRequestsByStudentAsync(student.Id);
    }

    public async Task<(bool Success, string Message)> CreateTransferRequestAsync(int userId, RoomTransferRequestCreateDto dto)
    {
        var student = await _studentRepository.GetByUserIdAsync(userId);
        if (student is null)
        {
            return (false, "Không tìm thấy hồ sơ sinh viên.");
        }

        var activeContract = await _contractRepository.GetActiveByStudentIdAsync(student.Id);
        if (activeContract is null)
        {
            return (false, "Bạn chưa có phòng đang ở để gửi yêu cầu chuyển phòng.");
        }

        var hasPendingReturnRequest = await _context.RoomReturnRequests.AnyAsync(x =>
            x.StudentId == student.Id &&
            x.Status == RequestStatus.Pending);

        if (hasPendingReturnRequest)
        {
            return (false, "Bạn đang có yêu cầu trả phòng chờ xử lý nên không thể gửi yêu cầu chuyển phòng.");
        }

        if (activeContract.RoomId == dto.DesiredRoomId)
        {
            return (false, "Bạn đang ở chính phòng này.");
        }

        var desiredRoom = await _context.Rooms.FindAsync(dto.DesiredRoomId);
        if (desiredRoom is null || desiredRoom.Status == RoomStatus.Maintenance || desiredRoom.CurrentOccupancy >= desiredRoom.Capacity)
        {
            return (false, "Phòng mong muốn không còn chỗ trống.");
        }

        var hasPendingRequest = await _context.RoomTransferRequests.AnyAsync(x =>
            x.StudentId == student.Id && x.Status == RequestStatus.Pending);

        if (hasPendingRequest)
        {
            return (false, "Bạn đã có một yêu cầu chuyển phòng đang chờ xử lý.");
        }

        _context.RoomTransferRequests.Add(new RoomTransferRequest
        {
            StudentId = student.Id,
            CurrentRoomId = activeContract.RoomId,
            DesiredRoomId = dto.DesiredRoomId,
            Reason = dto.Reason
        });

        await _context.SaveChangesAsync();
        return (true, "Gửi yêu cầu chuyển phòng thành công.");
    }

    public async Task<(bool Success, string Message)> CreateReturnRequestAsync(int userId, ReturnRoomDto dto)
    {
        var student = await _studentRepository.GetByUserIdAsync(userId);
        if (student is null)
        {
            return (false, "Không tìm thấy hồ sơ sinh viên.");
        }

        var activeContract = await _contractRepository.GetActiveByStudentIdAsync(student.Id);
        if (activeContract is null)
        {
            return (false, "Bạn chưa có hợp đồng đang ở để trả phòng.");
        }

        if (dto.ContractId != activeContract.Id)
        {
            return (false, "Yêu cầu trả phòng không khớp với hợp đồng hiện tại.");
        }

        var hasPendingRequest = await _context.RoomReturnRequests.AnyAsync(x =>
            x.StudentId == student.Id &&
            x.Status == RequestStatus.Pending);

        if (hasPendingRequest)
        {
            return (false, "Bạn đã có một yêu cầu trả phòng đang chờ xử lý.");
        }

        var returnInfo = await _contractService.GetReturnRoomViewModelAsync(activeContract.Id);
        if (returnInfo is null || !returnInfo.CanReturn)
        {
            return (false, "Bạn chưa đủ điều kiện để gửi yêu cầu trả phòng.");
        }

        _context.RoomReturnRequests.Add(new RoomReturnRequest
        {
            StudentId = student.Id,
            ContractId = activeContract.Id,
            RoomId = activeContract.RoomId,
            Note = dto.Note
        });

        await _context.SaveChangesAsync();
        return (true, "Đã gửi yêu cầu trả phòng. Vui lòng chờ quản trị viên xác nhận.");
    }

    public async Task<(bool Success, string Message)> ReviewTransferRequestAsync(ReviewTransferRequestDto dto, int adminUserId)
    {
        var request = await _requestRepository.GetTransferRequestByIdAsync(dto.RequestId);
        if (request is null)
        {
            return (false, "Không tìm thấy yêu cầu chuyển phòng.");
        }

        if (request.Status != RequestStatus.Pending)
        {
            return (false, "Yêu cầu này đã được xử lý.");
        }

        request.ProcessedAt = DateTime.UtcNow;
        request.ProcessedByUserId = adminUserId;
        request.AdminNote = dto.AdminNote;

        if (!dto.IsApproved)
        {
            request.Status = RequestStatus.Rejected;
            await _context.SaveChangesAsync();
            return (true, "Đã từ chối yêu cầu chuyển phòng.");
        }

        var contract = await _context.Contracts
            .Include(x => x.Room)
            .FirstOrDefaultAsync(x => x.StudentId == request.StudentId && x.Status == ContractStatus.Active);

        if (contract is null)
        {
            return (false, "Sinh viên không có hợp đồng đang hoạt động.");
        }

        var desiredRoom = await _context.Rooms.FindAsync(request.DesiredRoomId);
        if (desiredRoom is null || desiredRoom.Status == RoomStatus.Maintenance || desiredRoom.CurrentOccupancy >= desiredRoom.Capacity)
        {
            return (false, "Phòng đích không còn chỗ trống.");
        }

        if (contract.Room is not null && contract.Room.CurrentOccupancy > 0)
        {
            contract.Room.CurrentOccupancy -= 1;
            RefreshRoomStatus(contract.Room);
        }

        desiredRoom.CurrentOccupancy += 1;
        RefreshRoomStatus(desiredRoom);

        contract.RoomId = desiredRoom.Id;
        contract.MonthlyPrice = desiredRoom.PricePerMonth;
        contract.UpdatedAt = DateTime.UtcNow;
        contract.Notes = $"{contract.Notes}\nChuyển sang phòng {desiredRoom.RoomCode} ngày {DateTime.Today:dd/MM/yyyy}.";

        request.CurrentRoomId = contract.Room?.Id;
        request.Status = RequestStatus.Completed;

        await _context.SaveChangesAsync();
        return (true, "Đã duyệt và chuyển phòng thành công.");
    }

    public async Task<(bool Success, string Message)> ReviewReturnRequestAsync(ReviewReturnRequestDto dto, int adminUserId)
    {
        var request = await _requestRepository.GetReturnRequestByIdAsync(dto.RequestId);
        if (request is null)
        {
            return (false, "Không tìm thấy yêu cầu trả phòng.");
        }

        if (request.Status != RequestStatus.Pending)
        {
            return (false, "Yêu cầu trả phòng này đã được xử lý.");
        }

        if (!dto.IsApproved)
        {
            request.Status = RequestStatus.Rejected;
            request.ProcessedAt = DateTime.UtcNow;
            request.ProcessedByUserId = adminUserId;
            request.AdminNote = dto.AdminNote;
            await _context.SaveChangesAsync();
            return (true, "Đã từ chối yêu cầu trả phòng.");
        }

        var combinedNote = string.Join(" | ", new[]
        {
            string.IsNullOrWhiteSpace(request.Note) ? null : $"SV: {request.Note.Trim()}",
            string.IsNullOrWhiteSpace(dto.AdminNote) ? null : $"QTV: {dto.AdminNote.Trim()}"
        }.Where(x => !string.IsNullOrWhiteSpace(x)));

        var returnResult = await _contractService.ReturnRoomAsync(new ReturnRoomDto
        {
            ContractId = request.ContractId,
            Note = string.IsNullOrWhiteSpace(combinedNote) ? null : combinedNote
        });

        if (!returnResult.Success)
        {
            return returnResult;
        }

        request.Status = RequestStatus.Completed;
        request.ProcessedAt = DateTime.UtcNow;
        request.ProcessedByUserId = adminUserId;
        request.AdminNote = dto.AdminNote;
        await _context.SaveChangesAsync();

        return (true, "Đã duyệt yêu cầu trả phòng thành công.");
    }

    public async Task<(bool Success, string Message)> CreateRepairRequestAsync(int userId, RepairRequestCreateDto dto)
    {
        var student = await _studentRepository.GetByUserIdAsync(userId);
        if (student is null)
        {
            return (false, "Không tìm thấy hồ sơ sinh viên.");
        }

        var activeContract = await _contractRepository.GetActiveByStudentIdAsync(student.Id);
        if (activeContract is null || activeContract.RoomId != dto.RoomId)
        {
            return (false, "Bạn chỉ được báo hỏng cho phòng hiện tại của mình.");
        }

        var hasPendingReturnRequest = await _context.RoomReturnRequests.AnyAsync(x =>
            x.StudentId == student.Id &&
            x.Status == RequestStatus.Pending);

        if (hasPendingReturnRequest)
        {
            return (false, "Bạn đang có yêu cầu trả phòng chờ xử lý nên không thể gửi báo hỏng mới.");
        }

        _context.RepairRequests.Add(new RepairRequest
        {
            StudentId = student.Id,
            RoomId = dto.RoomId,
            Title = dto.Title,
            Description = dto.Description,
            Priority = dto.Priority
        });

        await _context.SaveChangesAsync();
        return (true, "Gửi báo hỏng thiết bị thành công.");
    }

    public async Task<(bool Success, string Message)> ReviewRepairRequestAsync(ReviewRepairRequestDto dto, int adminUserId)
    {
        var request = await _requestRepository.GetRepairRequestByIdAsync(dto.RequestId);
        if (request is null)
        {
            return (false, "Không tìm thấy yêu cầu sửa chữa.");
        }

        if (request.Status != RequestStatus.Pending && request.Status != RequestStatus.Approved)
        {
            return (false, "Yêu cầu này đã hoàn tất hoặc bị từ chối.");
        }

        request.ProcessedByUserId = adminUserId;
        request.ProcessedAt = DateTime.UtcNow;
        request.AdminNote = dto.AdminNote;
        request.Status = dto.NewStatus;

        if (dto.NewStatus == RequestStatus.Completed)
        {
            request.CompletedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();
        return (true, "Cập nhật yêu cầu sửa chữa thành công.");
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

