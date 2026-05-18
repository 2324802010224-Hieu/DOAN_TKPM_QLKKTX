using DormitoryManagementSystem.DataAccess.Data;
using DormitoryManagementSystem.Model.DTOs;
using DormitoryManagementSystem.Model.Models;
using Microsoft.EntityFrameworkCore;

namespace DormitoryManagementSystem.Business;

public class MeterReadingService : IMeterReadingService
{
    private readonly ApplicationDbContext _context;

    public MeterReadingService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<MeterReading>> GetAllAsync()
    {
        return await _context.MeterReadings
            .Include(x => x.Room)
            .Include(x => x.CreatedByUser)
            .OrderByDescending(x => x.ReadingYear)
            .ThenByDescending(x => x.ReadingMonth)
            .ThenBy(x => x.Room!.RoomCode)
            .ToListAsync();
    }

    public async Task<MeterReading?> GetByIdAsync(int id)
    {
        return await _context.MeterReadings
            .Include(x => x.Room)
            .Include(x => x.CreatedByUser)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<MeterReadingDefaultsDto> GetDefaultsAsync(int roomId, int readingMonth, int readingYear)
    {
        var previousReading = await _context.MeterReadings
            .Where(x => x.RoomId == roomId &&
                (x.ReadingYear < readingYear ||
                (x.ReadingYear == readingYear && x.ReadingMonth <= readingMonth)))
            .OrderByDescending(x => x.ReadingYear)
            .ThenByDescending(x => x.ReadingMonth)
            .FirstOrDefaultAsync();

        if (previousReading is null)
        {
            return new MeterReadingDefaultsDto();
        }

        var hasReadingForSelectedPeriod = previousReading.ReadingMonth == readingMonth &&
            previousReading.ReadingYear == readingYear;

        return new MeterReadingDefaultsDto
        {
            PreviousElectricNumber = previousReading.CurrentElectricNumber,
            PreviousWaterNumber = previousReading.CurrentWaterNumber,
            HasPreviousReading = true,
            HasReadingForSelectedPeriod = hasReadingForSelectedPeriod,
            PreviousReadingLabel = hasReadingForSelectedPeriod
                ? $"Phòng này đã có chỉ số tháng {previousReading.ReadingMonth:D2}/{previousReading.ReadingYear}. Đang hiển thị mốc gần nhất của kỳ đó; nếu nhập mới, vui lòng chọn kỳ tiếp theo."
                : $"Lấy từ chỉ số tháng {previousReading.ReadingMonth:D2}/{previousReading.ReadingYear}."
        };
    }

    public async Task<(bool Success, string Message)> CreateAsync(MeterReadingDto dto, int createdByUserId)
    {
        var room = await _context.Rooms.FindAsync(dto.RoomId);
        if (room is null)
        {
            return (false, "Không tìm thấy phòng.");
        }

        var duplicated = await _context.MeterReadings.AnyAsync(x =>
            x.RoomId == dto.RoomId &&
            x.ReadingMonth == dto.ReadingMonth &&
            x.ReadingYear == dto.ReadingYear);

        if (duplicated)
        {
            return (false, "Phòng này đã có chỉ số điện nước trong tháng đã chọn.");
        }

        var defaults = await GetDefaultsAsync(dto.RoomId, dto.ReadingMonth, dto.ReadingYear);
        dto.PreviousElectricNumber = defaults.PreviousElectricNumber;
        dto.PreviousWaterNumber = defaults.PreviousWaterNumber;

        if (dto.CurrentElectricNumber < dto.PreviousElectricNumber || dto.CurrentWaterNumber < dto.PreviousWaterNumber)
        {
            return (false, "Chỉ số mới phải lớn hơn hoặc bằng chỉ số cũ.");
        }

        var meterReading = new MeterReading
        {
            RoomId = dto.RoomId,
            ReadingMonth = dto.ReadingMonth,
            ReadingYear = dto.ReadingYear,
            PreviousElectricNumber = dto.PreviousElectricNumber,
            CurrentElectricNumber = dto.CurrentElectricNumber,
            PreviousWaterNumber = dto.PreviousWaterNumber,
            CurrentWaterNumber = dto.CurrentWaterNumber,
            Notes = dto.Notes,
            CreatedByUserId = createdByUserId
        };

        _context.MeterReadings.Add(meterReading);
        await _context.SaveChangesAsync();
        return (true, "Nhập chỉ số điện nước thành công.");
    }

    public async Task<(bool Success, string Message)> DeleteAsync(int id)
    {
        var meterReading = await _context.MeterReadings
            .Include(x => x.Room)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (meterReading is null)
        {
            return (false, "Không tìm thấy chỉ số điện nước cần xóa.");
        }

        _context.MeterReadings.Remove(meterReading);
        await _context.SaveChangesAsync();

        return (true, $"Đã xóa chỉ số điện nước của phòng {meterReading.Room?.RoomCode} tháng {meterReading.ReadingMonth:D2}/{meterReading.ReadingYear}.");
    }
}

