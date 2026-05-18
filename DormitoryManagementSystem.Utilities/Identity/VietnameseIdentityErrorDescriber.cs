using Microsoft.AspNetCore.Identity;

namespace DormitoryManagementSystem.Utilities.Identity;

public class VietnameseIdentityErrorDescriber : IdentityErrorDescriber
{
    public override IdentityError DefaultError()
        => Create(nameof(DefaultError), "Đã xảy ra lỗi không xác định.");

    public override IdentityError ConcurrencyFailure()
        => Create(nameof(ConcurrencyFailure), "Dữ liệu vừa được thay đổi. Vui lòng thử lại.");

    public override IdentityError PasswordMismatch()
        => Create(nameof(PasswordMismatch), "Mật khẩu không chính xác.");

    public override IdentityError InvalidToken()
        => Create(nameof(InvalidToken), "Mã xác thực không hợp lệ.");

    public override IdentityError LoginAlreadyAssociated()
        => Create(nameof(LoginAlreadyAssociated), "Tài khoản đăng nhập này đã được liên kết với người dùng khác.");

    public override IdentityError InvalidUserName(string? userName)
        => Create(nameof(InvalidUserName), $"Tên đăng nhập '{userName}' không hợp lệ.");

    public override IdentityError InvalidEmail(string? email)
        => Create(nameof(InvalidEmail), $"Email '{email}' không hợp lệ.");

    public override IdentityError DuplicateUserName(string userName)
        => Create(nameof(DuplicateUserName), $"Tên đăng nhập '{userName}' đã tồn tại.");

    public override IdentityError DuplicateEmail(string email)
        => Create(nameof(DuplicateEmail), $"Email '{email}' đã tồn tại.");

    public override IdentityError InvalidRoleName(string? role)
        => Create(nameof(InvalidRoleName), $"Vai trò '{role}' không hợp lệ.");

    public override IdentityError DuplicateRoleName(string role)
        => Create(nameof(DuplicateRoleName), $"Vai trò '{role}' đã tồn tại.");

    public override IdentityError UserAlreadyHasPassword()
        => Create(nameof(UserAlreadyHasPassword), "Người dùng đã có mật khẩu.");

    public override IdentityError UserLockoutNotEnabled()
        => Create(nameof(UserLockoutNotEnabled), "Tài khoản này chưa bật khóa đăng nhập.");

    public override IdentityError UserAlreadyInRole(string role)
        => Create(nameof(UserAlreadyInRole), $"Người dùng đã thuộc vai trò '{role}'.");

    public override IdentityError UserNotInRole(string role)
        => Create(nameof(UserNotInRole), $"Người dùng không thuộc vai trò '{role}'.");

    public override IdentityError PasswordTooShort(int length)
        => Create(nameof(PasswordTooShort), $"Mật khẩu phải có ít nhất {length} ký tự.");

    public override IdentityError PasswordRequiresNonAlphanumeric()
        => Create(nameof(PasswordRequiresNonAlphanumeric), "Mật khẩu phải có ít nhất một ký tự đặc biệt.");

    public override IdentityError PasswordRequiresDigit()
        => Create(nameof(PasswordRequiresDigit), "Mật khẩu phải có ít nhất một chữ số.");

    public override IdentityError PasswordRequiresLower()
        => Create(nameof(PasswordRequiresLower), "Mật khẩu phải có ít nhất một chữ thường.");

    public override IdentityError PasswordRequiresUpper()
        => Create(nameof(PasswordRequiresUpper), "Mật khẩu phải có ít nhất một chữ in hoa.");

    private static IdentityError Create(string code, string description)
        => new()
        {
            Code = code,
            Description = description
        };
}

