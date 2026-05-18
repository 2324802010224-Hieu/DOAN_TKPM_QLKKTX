using DormitoryManagementSystem.Model.DTOs;
using DormitoryManagementSystem.Model.Models;

namespace DormitoryManagementSystem.Business;

public interface IMeterReadingService
{
    Task<List<MeterReading>> GetAllAsync();
    Task<MeterReading?> GetByIdAsync(int id);
    Task<MeterReadingDefaultsDto> GetDefaultsAsync(int roomId, int readingMonth, int readingYear);
    Task<(bool Success, string Message)> CreateAsync(MeterReadingDto dto, int createdByUserId);
    Task<(bool Success, string Message)> DeleteAsync(int id);
}

