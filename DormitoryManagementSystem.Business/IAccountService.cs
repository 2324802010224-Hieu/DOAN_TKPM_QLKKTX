using DormitoryManagementSystem.Model.DTOs;
using DormitoryManagementSystem.Model.Models;
using Microsoft.AspNetCore.Identity;

namespace DormitoryManagementSystem.Business;

public interface IAccountService
{
    Task<IdentityResult> RegisterStudentAsync(RegisterDto dto);
    Task<SignInResult> LoginAsync(LoginDto dto);
    Task LogoutAsync();
    Task<List<User>> GetAccountsAsync();
    Task<User?> GetUserByIdAsync(int userId);
    Task<IdentityResult> CreateAccountAsync(AccountCreateDto dto);
    Task<bool> ToggleStatusAsync(int userId);
}

