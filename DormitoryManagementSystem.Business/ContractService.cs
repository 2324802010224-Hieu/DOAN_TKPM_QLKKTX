using DormitoryManagementSystem.DataAccess.Data;
using DormitoryManagementSystem.Model.DTOs;
using DormitoryManagementSystem.Model.Models;
using DormitoryManagementSystem.Model.Models.Enums;
using DormitoryManagementSystem.DataAccess.Repositories;
using Microsoft.EntityFrameworkCore;

namespace DormitoryManagementSystem.Business;

public class ContractService : IContractService
{
    private readonly ApplicationDbContext _context;
    private readonly IContractRepository _contractRepository;
    private readonly IStudentRepository _studentRepository;
    private readonly IRoomRepository _roomRepository;

    public ContractService(
        ApplicationDbContext context,
        IContractRepository contractRepository,
        IStudentRepository studentRepository,
        IRoomRepository roomRepository)
    {
        _context = context;
        _contractRepository = contractRepository;
        _studentRepository = studentRepository;
        _roomRepository = roomRepository;
    }

    public Task<List<Contract>> GetAllContractsAsync()
    {
        return _contractRepository.GetAllAsync();
    }

    public Task<List<Contract>> GetPendingContractsAsync()
    {
        return _contractRepository.GetPendingAsync();
    }

    public Task<Contract?> GetByIdAsync(int id)
    {
        return _contractRepository.GetByIdAsync(id);
    }

    public async Task<Contract?> GetActiveContractByUserIdAsync(int userId)
    {
        var student = await _studentRepository.GetByUserIdAsync(userId);
        if (student is null)
        {
            return null;
        }

        return await _context.Contracts
            .Include(x => x.Room)
            .Include(x => x.Student)
                .ThenInclude(x => x!.User)
            .FirstOrDefaultAsync(x => x.StudentId == student.Id && x.Status == ContractStatus.Active);
    }

    public async Task<(bool Success, string Message)> AssignStudentToRoomAsync(AssignRoomDto dto)
    {
        var student = await _studentRepository.GetByIdAsync(dto.StudentId);
        if (student is null)
        {
            return (false, "Sinh viên không tồn tại.");
        }

        var room = await _context.Rooms.FindAsync(dto.RoomId);
        if (room is null)
        {
            return (false, "Phòng không tồn tại.");
        }

        if (room.Status == RoomStatus.Maintenance)
        {
            return (false, "Phòng đang bảo trì, không thể phân phòng.");
        }

        if (room.CurrentOccupancy >= room.Capacity)
        {
            return (false, "Phòng đã đầy.");
        }

        var hasActiveContract = await _context.Contracts.AnyAsync(x =>
            x.StudentId == dto.StudentId &&
            (x.Status == ContractStatus.Active || x.Status == ContractStatus.Pending));

        if (hasActiveContract)
        {
            return (false, "Sinh viên đang có hợp đồng hoạt động hoặc chờ duyệt.");
        }

        var contract = new Contract
        {
            ContractNumber = GenerateCode("HD"),
            StudentId = dto.StudentId,
            RoomId = dto.RoomId,
            StartDate = dto.StartDate,
            DepositAmount = dto.DepositAmount,
            MonthlyPrice = room.PricePerMonth,
            Status = ContractStatus.Active,
            Notes = dto.Notes,
            IsStudentInitiated = false
        };

        room.CurrentOccupancy += 1;
        RefreshRoomStatus(room);

        _context.Contracts.Add(contract);
        await _context.SaveChangesAsync();

        return (true, "Phân sinh viên vào phòng thành công.");
    }

    public async Task<(bool Success, string Message)> RegisterRoomAsync(int userId, StudentRoomRegistrationDto dto)
    {
        var student = await _studentRepository.GetByUserIdAsync(userId);
        if (student is null)
        {
            return (false, "Không tìm thấy hồ sơ sinh viên.");
        }

        var room = await _context.Rooms.FindAsync(dto.RoomId);
        if (room is null)
        {
            return (false, "Phòng không tồn tại.");
        }

        if (room.Status == RoomStatus.Maintenance || room.CurrentOccupancy >= room.Capacity)
        {
            return (false, "Phòng không còn chỗ trống.");
        }

        var hasOpenContract = await _context.Contracts.AnyAsync(x =>
            x.StudentId == student.Id &&
            (x.Status == ContractStatus.Active || x.Status == ContractStatus.Pending));

        if (hasOpenContract)
        {
            return (false, "Bạn đang có hợp đồng đang ở hoặc yêu cầu chờ duyệt.");
        }

        var contract = new Contract
        {
            ContractNumber = GenerateCode("YC"),
            StudentId = student.Id,
            RoomId = room.Id,
            StartDate = dto.StartDate,
            DepositAmount = dto.DepositAmount,
            MonthlyPrice = room.PricePerMonth,
            Status = ContractStatus.Pending,
            IsStudentInitiated = true,
            Notes = dto.Notes
        };

        _context.Contracts.Add(contract);
        await _context.SaveChangesAsync();

        return (true, "Đăng ký thuê phòng thành công. Vui lòng chờ quản trị viên duyệt.");
    }

    public async Task<(bool Success, string Message)> ApprovePendingContractAsync(int contractId, string? note)
    {
        var contract = await _contractRepository.GetByIdAsync(contractId);
        if (contract is null || contract.Room is null)
        {
            return (false, "Không tìm thấy yêu cầu đăng ký.");
        }

        if (contract.Status != ContractStatus.Pending)
        {
            return (false, "Chỉ có thể duyệt hợp đồng đang chờ.");
        }

        var hasActiveContract = await _context.Contracts.AnyAsync(x =>
            x.StudentId == contract.StudentId &&
            x.Id != contract.Id &&
            x.Status == ContractStatus.Active);

        if (hasActiveContract)
        {
            return (false, "Sinh viên đã có hợp đồng đang hoạt động.");
        }

        if (contract.Room.Status == RoomStatus.Maintenance || contract.Room.CurrentOccupancy >= contract.Room.Capacity)
        {
            return (false, "Phòng không còn khả năng tiếp nhận.");
        }

        contract.Status = ContractStatus.Active;
        contract.UpdatedAt = DateTime.UtcNow;
        if (!TryAppendContractNote(contract.Notes, "Duyệt hợp đồng", note, out var approvedNote))
        {
            return (false, "Ghi chú quá dài, vui lòng rút gọn trước khi duyệt hợp đồng.");
        }

        contract.Notes = approvedNote;

        contract.Room.CurrentOccupancy += 1;
        RefreshRoomStatus(contract.Room);

        await _context.SaveChangesAsync();
        return (true, "Duyệt đăng ký thuê phòng thành công.");
    }

    public async Task<ReturnRoomViewModel?> GetReturnRoomViewModelAsync(int contractId)
    {
        var contract = await _contractRepository.GetByIdAsync(contractId);
        if (contract is null)
        {
            return null;
        }

        return new ReturnRoomViewModel
        {
            Contract = contract,
            Form = new ReturnRoomDto
            {
                ContractId = contract.Id
            },
            Conditions = await BuildReturnRoomConditionsAsync(contract)
        };
    }

    public async Task<(bool Success, string Message)> ReturnRoomAsync(ReturnRoomDto dto)
    {
        var contract = await _contractRepository.GetByIdAsync(dto.ContractId);
        if (contract is null || contract.Room is null)
        {
            return (false, "Không tìm thấy hợp đồng.");
        }

        var conditions = await BuildReturnRoomConditionsAsync(contract);
        var failedConditions = conditions.Where(x => !x.IsSatisfied).ToList();
        if (failedConditions.Count != 0)
        {
            return (false, $"Chưa thể trả phòng. {string.Join(" ", failedConditions.Select(x => x.Detail))}");
        }

        contract.Status = ContractStatus.Completed;
        contract.EndDate = DateTime.Today;
        contract.UpdatedAt = DateTime.UtcNow;
        if (!TryAppendContractNote(contract.Notes, "Trả phòng", dto.Note, out var returnNote))
        {
            return (false, "Ghi chú quá dài, vui lòng rút gọn trước khi xác nhận trả phòng.");
        }

        contract.Notes = returnNote;

        if (contract.Room.CurrentOccupancy > 0)
        {
            contract.Room.CurrentOccupancy -= 1;
        }

        RefreshRoomStatus(contract.Room);
        await _context.SaveChangesAsync();

        return (true, "Trả phòng thành công.");
    }

    private async Task<List<ReturnRoomConditionDto>> BuildReturnRoomConditionsAsync(Contract contract)
    {
        var unpaidInvoiceCount = contract.Invoices.Count(x => x.Status != InvoiceStatus.Paid);
        var pendingTransferRequestCount = await _context.RoomTransferRequests.CountAsync(x =>
            x.StudentId == contract.StudentId &&
            x.Status == RequestStatus.Pending);
        var openRepairRequestCount = await _context.RepairRequests.CountAsync(x =>
            x.StudentId == contract.StudentId &&
            x.RoomId == contract.RoomId &&
            (x.Status == RequestStatus.Pending || x.Status == RequestStatus.Approved));
        var roomHasOccupancy = contract.Room is not null && contract.Room.CurrentOccupancy > 0;

        return new List<ReturnRoomConditionDto>
        {
            new()
            {
                Label = "Hợp đồng đang hiệu lực",
                IsSatisfied = contract.Status == ContractStatus.Active,
                Detail = contract.Status == ContractStatus.Active
                    ? "Hợp đồng hiện đang ở trạng thái hoạt động."
                    : "Hợp đồng không còn ở trạng thái hoạt động nên không thể trả phòng."
            },
            new()
            {
                Label = "Tất cả hóa đơn của hợp đồng đã được thanh toán",
                IsSatisfied = unpaidInvoiceCount == 0,
                Detail = unpaidInvoiceCount == 0
                    ? "Không còn hóa đơn chờ thanh toán hoặc quá hạn."
                    : $"Còn {unpaidInvoiceCount} hóa đơn chưa hoàn tất thanh toán."
            },
            new()
            {
                Label = "Không có yêu cầu chuyển phòng đang chờ xử lý",
                IsSatisfied = pendingTransferRequestCount == 0,
                Detail = pendingTransferRequestCount == 0
                    ? "Không có yêu cầu chuyển phòng đang chờ."
                    : $"Còn {pendingTransferRequestCount} yêu cầu chuyển phòng đang chờ xử lý."
            },
            new()
            {
                Label = "Không có yêu cầu báo hỏng chưa hoàn tất",
                IsSatisfied = openRepairRequestCount == 0,
                Detail = openRepairRequestCount == 0
                    ? "Không có yêu cầu sửa chữa nào còn mở."
                    : $"Còn {openRepairRequestCount} yêu cầu báo hỏng chưa hoàn tất."
            },
            new()
            {
                Label = "Phòng đang có người ở để thực hiện bàn giao",
                IsSatisfied = roomHasOccupancy,
                Detail = roomHasOccupancy
                    ? "Số lượng người ở hiện tại của phòng cho phép thực hiện trả phòng."
                    : "Dữ liệu sức chứa hiện tại của phòng không hợp lệ để thực hiện trả phòng."
            }
        };
    }

    private static void RefreshRoomStatus(Room room)
    {
        if (room.Status == RoomStatus.Maintenance)
        {
            return;
        }

        room.Status = room.CurrentOccupancy >= room.Capacity ? RoomStatus.Full : RoomStatus.Available;
    }

    private static string GenerateCode(string prefix)
    {
        return $"{prefix}{DateTime.Now:yyyyMMddHHmmssfff}";
    }

    private static bool TryAppendContractNote(string? currentNote, string actionLabel, string? note, out string? updatedNote)
    {
        if (string.IsNullOrWhiteSpace(note))
        {
            updatedNote = currentNote;
            return true;
        }

        var prefix = string.IsNullOrWhiteSpace(currentNote) ? string.Empty : $"{currentNote}{Environment.NewLine}";
        var candidate = $"{prefix}{actionLabel} ({DateTime.Now:dd/MM/yyyy HH:mm}): {note.Trim()}";
        if (candidate.Length > 500)
        {
            updatedNote = currentNote;
            return false;
        }

        updatedNote = candidate;
        return true;
    }
}

