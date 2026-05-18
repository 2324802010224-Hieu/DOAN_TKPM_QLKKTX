using DormitoryManagementSystem.DataAccess.Data;
using DormitoryManagementSystem.Model.DTOs;
using DormitoryManagementSystem.Model.Models;
using DormitoryManagementSystem.Model.Models.Enums;
using DormitoryManagementSystem.DataAccess.Repositories;
using Microsoft.EntityFrameworkCore;

namespace DormitoryManagementSystem.Business;

public class InvoiceService : IInvoiceService
{
    private readonly ApplicationDbContext _context;
    private readonly IInvoiceRepository _invoiceRepository;
    private readonly IStudentRepository _studentRepository;
    private readonly IContractRepository _contractRepository;

    public InvoiceService(
        ApplicationDbContext context,
        IInvoiceRepository invoiceRepository,
        IStudentRepository studentRepository,
        IContractRepository contractRepository)
    {
        _context = context;
        _invoiceRepository = invoiceRepository;
        _studentRepository = studentRepository;
        _contractRepository = contractRepository;
    }

    public Task<List<Invoice>> GetAllAsync()
    {
        return _invoiceRepository.GetAllAsync();
    }

    public Task<Invoice?> GetByIdAsync(int id)
    {
        return _invoiceRepository.GetByIdAsync(id);
    }

    public async Task<List<Invoice>> GetStudentInvoicesAsync(int userId)
    {
        var student = await _studentRepository.GetByUserIdAsync(userId);
        return student is null ? new List<Invoice>() : await _invoiceRepository.GetByStudentIdAsync(student.Id);
    }

    public async Task<List<Payment>> GetStudentPaymentsAsync(int userId)
    {
        var student = await _studentRepository.GetByUserIdAsync(userId);
        if (student is null)
        {
            return new List<Payment>();
        }

        return await _context.Payments
            .Include(x => x.Invoice)
                .ThenInclude(x => x!.Room)
            .Where(x => x.StudentId == student.Id)
            .OrderByDescending(x => x.PaymentDate)
            .ToListAsync();
    }

    public async Task<(bool Success, string Message)> CreateMonthlyInvoiceAsync(InvoiceCreateDto dto)
    {
        var contract = await _contractRepository.GetByIdAsync(dto.ContractId);
        if (contract is null || contract.Room is null || contract.Student is null)
        {
            return (false, "Không tìm thấy hợp đồng.");
        }

        if (contract.Status != ContractStatus.Active)
        {
            return (false, "Chỉ có thể tạo hóa đơn cho hợp đồng đang hoạt động.");
        }

        if (await _invoiceRepository.ExistsForContractMonthAsync(dto.ContractId, dto.BillingMonth, dto.BillingYear))
        {
            return (false, "Hóa đơn của hợp đồng này trong tháng đã tồn tại.");
        }

        var meterReading = await _context.MeterReadings
            .FirstOrDefaultAsync(x =>
                x.RoomId == contract.RoomId &&
                x.ReadingMonth == dto.BillingMonth &&
                x.ReadingYear == dto.BillingYear);

        if (meterReading is null)
        {
            return (false, "Chưa có chỉ số điện nước của phòng trong tháng đã chọn.");
        }

        var electricUsage = Math.Max(0, meterReading.CurrentElectricNumber - meterReading.PreviousElectricNumber);
        var waterUsage = Math.Max(0, meterReading.CurrentWaterNumber - meterReading.PreviousWaterNumber);

        var roomFee = contract.MonthlyPrice;
        var electricityFee = electricUsage * contract.Room.ElectricityPricePerUnit;
        var waterFee = waterUsage * contract.Room.WaterPricePerUnit;
        var total = roomFee + electricityFee + waterFee + dto.OtherFee;

        var invoice = new Invoice
        {
            InvoiceNumber = GenerateCode("HDT"),
            ContractId = contract.Id,
            RoomId = contract.RoomId,
            StudentId = contract.StudentId,
            BillingMonth = dto.BillingMonth,
            BillingYear = dto.BillingYear,
            RoomFee = roomFee,
            ElectricityFee = electricityFee,
            WaterFee = waterFee,
            OtherFee = dto.OtherFee,
            TotalAmount = total,
            DueDate = dto.DueDate,
            Status = InvoiceStatus.Pending,
            Notes = dto.Notes
        };

        _context.Invoices.Add(invoice);
        await _context.SaveChangesAsync();
        return (true, "Tạo hóa đơn tháng thành công.");
    }

    public async Task<(bool Success, string Message)> SubmitStudentPaymentAsync(int userId, StudentPaymentCreateDto dto)
    {
        var student = await _studentRepository.GetByUserIdAsync(userId);
        if (student is null)
        {
            return (false, "Không tìm thấy thông tin sinh viên.");
        }

        var invoice = await _invoiceRepository.GetByIdAsync(dto.InvoiceId);
        if (invoice is null || invoice.StudentId != student.Id)
        {
            return (false, "Không tìm thấy hóa đơn phù hợp.");
        }

        if (invoice.Status == InvoiceStatus.Paid)
        {
            return (false, "Hóa đơn này đã được thanh toán.");
        }

        if (invoice.Payments.Any(x => !x.IsConfirmed))
        {
            return (false, "Hóa đơn này đang có yêu cầu thanh toán chờ xác nhận.");
        }

        var payment = new Payment
        {
            InvoiceId = invoice.Id,
            StudentId = student.Id,
            Amount = invoice.TotalAmount,
            PaymentDate = DateTime.UtcNow,
            PaymentMethod = dto.PaymentMethod,
            TransactionCode = string.IsNullOrWhiteSpace(dto.TransactionCode) ? null : dto.TransactionCode.Trim(),
            Notes = string.IsNullOrWhiteSpace(dto.Notes) ? null : dto.Notes.Trim(),
            IsConfirmed = false
        };

        _context.Payments.Add(payment);
        await _context.SaveChangesAsync();
        return (true, "Đã ghi nhận yêu cầu thanh toán. Quản trị viên sẽ xác nhận trong thời gian sớm nhất.");
    }

    public async Task<(bool Success, string Message)> ConfirmPaymentAsync(PaymentConfirmDto dto, int adminUserId)
    {
        var invoice = await _invoiceRepository.GetByIdAsync(dto.InvoiceId);
        if (invoice is null)
        {
            return (false, "Không tìm thấy hóa đơn.");
        }

        if (invoice.Status == InvoiceStatus.Paid)
        {
            return (false, "Hóa đơn đã được thanh toán.");
        }

        var pendingPayment = invoice.Payments
            .Where(x => !x.IsConfirmed)
            .OrderByDescending(x => x.PaymentDate)
            .FirstOrDefault();

        var amount = dto.Amount <= 0
            ? pendingPayment?.Amount ?? invoice.TotalAmount
            : dto.Amount;

        if (amount < invoice.TotalAmount)
        {
            return (false, "Số tiền thanh toán phải lớn hơn hoặc bằng tổng hóa đơn.");
        }

        if (pendingPayment is not null)
        {
            pendingPayment.Amount = amount;
            pendingPayment.PaymentMethod = dto.PaymentMethod;
            pendingPayment.TransactionCode = string.IsNullOrWhiteSpace(dto.TransactionCode)
                ? pendingPayment.TransactionCode
                : dto.TransactionCode.Trim();
            pendingPayment.Notes = string.IsNullOrWhiteSpace(dto.Notes)
                ? pendingPayment.Notes
                : dto.Notes.Trim();
            pendingPayment.IsConfirmed = true;
            pendingPayment.ConfirmedByUserId = adminUserId;
        }
        else
        {
            var payment = new Payment
            {
                InvoiceId = invoice.Id,
                StudentId = invoice.StudentId,
                Amount = amount,
                PaymentDate = DateTime.UtcNow,
                PaymentMethod = dto.PaymentMethod,
                TransactionCode = string.IsNullOrWhiteSpace(dto.TransactionCode) ? null : dto.TransactionCode.Trim(),
                Notes = string.IsNullOrWhiteSpace(dto.Notes) ? null : dto.Notes.Trim(),
                IsConfirmed = true,
                ConfirmedByUserId = adminUserId
            };

            _context.Payments.Add(payment);
        }

        invoice.Status = InvoiceStatus.Paid;
        invoice.PaidAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return (true, pendingPayment is null
            ? "Xác nhận thanh toán thành công."
            : "Đã xác nhận yêu cầu thanh toán của sinh viên.");
    }

    private static string GenerateCode(string prefix)
    {
        return $"{prefix}{DateTime.Now:yyyyMMddHHmmssfff}";
    }
}

