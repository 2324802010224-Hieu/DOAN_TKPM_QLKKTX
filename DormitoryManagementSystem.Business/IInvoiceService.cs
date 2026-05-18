using DormitoryManagementSystem.Model.DTOs;
using DormitoryManagementSystem.Model.Models;

namespace DormitoryManagementSystem.Business;

public interface IInvoiceService
{
    Task<List<Invoice>> GetAllAsync();
    Task<Invoice?> GetByIdAsync(int id);
    Task<List<Invoice>> GetStudentInvoicesAsync(int userId);
    Task<List<Payment>> GetStudentPaymentsAsync(int userId);
    Task<(bool Success, string Message)> CreateMonthlyInvoiceAsync(InvoiceCreateDto dto);
    Task<(bool Success, string Message)> SubmitStudentPaymentAsync(int userId, StudentPaymentCreateDto dto);
    Task<(bool Success, string Message)> ConfirmPaymentAsync(PaymentConfirmDto dto, int adminUserId);
}

