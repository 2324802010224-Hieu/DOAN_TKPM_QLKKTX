using DormitoryManagementSystem.DataAccess.Data;
using DormitoryManagementSystem.Model.DTOs;
using DormitoryManagementSystem.Model.Models;
using DormitoryManagementSystem.Model.Models.Constants;
using DormitoryManagementSystem.DataAccess.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DormitoryManagementSystem.Business;

public class AccountService : IAccountService
{
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;
    private readonly ApplicationDbContext _context;

    public AccountService(
        UserManager<User> userManager,
        SignInManager<User> signInManager,
        ApplicationDbContext context)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _context = context;
    }

    public async Task<IdentityResult> RegisterStudentAsync(RegisterDto dto)
    {
        if (await _userManager.Users.AnyAsync(x => x.UserName == dto.UserName))
        {
            return IdentityResult.Failed(new IdentityError { Description = "Tên đăng nhập đã tồn tại." });
        }

        if (await _context.Students.AnyAsync(x => x.StudentCode == dto.StudentCode))
        {
            return IdentityResult.Failed(new IdentityError { Description = "Mã sinh viên đã tồn tại." });
        }

        var user = new User
        {
            UserName = dto.UserName,
            Email = dto.Email,
            PhoneNumber = dto.PhoneNumber,
            FullName = dto.FullName,
            Address = dto.Address,
            IsActive = true,
            EmailConfirmed = true
        };

        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
        {
            return result;
        }

        await _userManager.AddToRoleAsync(user, RoleNames.Student);

        _context.Students.Add(new Student
        {
            UserId = user.Id,
            StudentCode = dto.StudentCode,
            FullName = dto.FullName,
            PhoneNumber = dto.PhoneNumber,
            DateOfBirth = dto.DateOfBirth,
            Gender = dto.Gender,
            Faculty = dto.Faculty,
            ClassName = dto.ClassName,
            Address = dto.Address,
            EmergencyContactName = dto.EmergencyContactName,
            EmergencyContactPhone = dto.EmergencyContactPhone
        });

        await _context.SaveChangesAsync();
        return result;
    }

    public async Task<SignInResult> LoginAsync(LoginDto dto)
    {
        var user = await _userManager.FindByNameAsync(dto.UserName);
        if (user is null || !user.IsActive)
        {
            return SignInResult.Failed;
        }

        var result = await _signInManager.PasswordSignInAsync(user, dto.Password, dto.RememberMe, false);
        if (result.Succeeded)
        {
            user.LastLoginAt = DateTime.UtcNow;
            await _userManager.UpdateAsync(user);
        }

        return result;
    }

    public async Task LogoutAsync()
    {
        await _signInManager.SignOutAsync();
    }

    public async Task<List<User>> GetAccountsAsync()
    {
        return await _userManager.Users
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();
    }

    public async Task<User?> GetUserByIdAsync(int userId)
    {
        return await _userManager.Users.Include(x => x.Student).FirstOrDefaultAsync(x => x.Id == userId);
    }

    public async Task<IdentityResult> CreateAccountAsync(AccountCreateDto dto)
    {
        if (await _userManager.Users.AnyAsync(x => x.UserName == dto.UserName))
        {
            return IdentityResult.Failed(new IdentityError { Description = "Tên đăng nhập đã tồn tại." });
        }

        var user = new User
        {
            UserName = dto.UserName,
            Email = dto.Email,
            PhoneNumber = dto.PhoneNumber,
            FullName = dto.FullName,
            IsActive = true,
            EmailConfirmed = true
        };

        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
        {
            return result;
        }

        await _userManager.AddToRoleAsync(user, dto.RoleName);

        if (dto.RoleName == RoleNames.Student)
        {
            _context.Students.Add(new Student
            {
                UserId = user.Id,
                StudentCode = string.IsNullOrWhiteSpace(dto.StudentCode) ? $"SV{DateTime.Now:yyyyMMddHHmmss}" : dto.StudentCode.Trim(),
                FullName = dto.FullName,
                PhoneNumber = dto.PhoneNumber,
                DateOfBirth = DateTime.Today.AddYears(-18)
            });

            await _context.SaveChangesAsync();
        }

        return result;
    }

    public async Task<bool> ToggleStatusAsync(int userId)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user is null)
        {
            return false;
        }

        user.IsActive = !user.IsActive;
        var result = await _userManager.UpdateAsync(user);
        return result.Succeeded;
    }
}

