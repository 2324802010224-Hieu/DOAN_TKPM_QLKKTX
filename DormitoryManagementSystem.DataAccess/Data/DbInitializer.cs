using DormitoryManagementSystem.Model.Models;
using DormitoryManagementSystem.Model.Models.Constants;
using DormitoryManagementSystem.Model.Models.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DormitoryManagementSystem.DataAccess.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
        var roleManager = serviceProvider.GetRequiredService<RoleManager<Role>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<User>>();

        await context.Database.MigrateAsync();

        if (!await roleManager.RoleExistsAsync(RoleNames.Admin))
        {
            await roleManager.CreateAsync(new Role { Name = RoleNames.Admin, NormalizedName = RoleNames.Admin.ToUpperInvariant() });
        }

        if (!await roleManager.RoleExistsAsync(RoleNames.Student))
        {
            await roleManager.CreateAsync(new Role { Name = RoleNames.Student, NormalizedName = RoleNames.Student.ToUpperInvariant() });
        }

        const string adminUserName = "admin";
        const string adminPassword = "Admin@123";

        var adminUser = await userManager.Users.FirstOrDefaultAsync(x => x.UserName == adminUserName);
        if (adminUser is null)
        {
            adminUser = new User
            {
                UserName = adminUserName,
                FullName = "Quản trị hệ thống",
                Email = "admin@ktx.local",
                PhoneNumber = "0900000000",
                IsActive = true,
                EmailConfirmed = true
            };

            var createAdminResult = await userManager.CreateAsync(adminUser, adminPassword);
            if (createAdminResult.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, RoleNames.Admin);
            }
        }

        const string studentUserName = "sv001";
        const string studentPassword = "Student@123";

        var studentUser = await userManager.Users.Include(x => x.Student).FirstOrDefaultAsync(x => x.UserName == studentUserName);
        if (studentUser is null)
        {
            studentUser = new User
            {
                UserName = studentUserName,
                FullName = "Nguyễn Văn Sinh Viên",
                Email = "sv001@ktx.local",
                PhoneNumber = "0912345678",
                IsActive = true,
                EmailConfirmed = true,
                Address = "Ký túc xá A"
            };

            var createStudentResult = await userManager.CreateAsync(studentUser, studentPassword);
            if (createStudentResult.Succeeded)
            {
                await userManager.AddToRoleAsync(studentUser, RoleNames.Student);
                context.Students.Add(new Student
                {
                    UserId = studentUser.Id,
                    StudentCode = "SV001",
                    FullName = studentUser.FullName,
                    DateOfBirth = new DateTime(2005, 1, 15),
                    Gender = Gender.Male,
                    PhoneNumber = studentUser.PhoneNumber ?? "0912345678",
                    Faculty = "Công nghệ thông tin",
                    ClassName = "CNTT01",
                    Address = "TP.HCM",
                    EmergencyContactName = "Nguyễn Văn A",
                    EmergencyContactPhone = "0901111111"
                });
                await context.SaveChangesAsync();
            }
        }

        if (!await context.Rooms.AnyAsync())
        {
            var sampleRooms = new List<Room>
            {
                new() { RoomCode = "A101", Building = "A", Floor = 1, Capacity = 4, CurrentOccupancy = 0, PricePerMonth = 800000, ElectricityPricePerUnit = 3500, WaterPricePerUnit = 15000, Status = RoomStatus.Available, Description = "Phòng máy lạnh, tầng 1." },
                new() { RoomCode = "A102", Building = "A", Floor = 1, Capacity = 4, CurrentOccupancy = 2, PricePerMonth = 800000, ElectricityPricePerUnit = 3500, WaterPricePerUnit = 15000, Status = RoomStatus.Available, Description = "Phòng gần khu tự học." },
                new() { RoomCode = "A201", Building = "A", Floor = 2, Capacity = 6, CurrentOccupancy = 6, PricePerMonth = 650000, ElectricityPricePerUnit = 3500, WaterPricePerUnit = 15000, Status = RoomStatus.Full, Description = "Phòng tiêu chuẩn 6 người." },
                new() { RoomCode = "B101", Building = "B", Floor = 1, Capacity = 4, CurrentOccupancy = 1, PricePerMonth = 850000, ElectricityPricePerUnit = 3800, WaterPricePerUnit = 16000, Status = RoomStatus.Available, Description = "Phòng mới nâng cấp." },
                new() { RoomCode = "B202", Building = "B", Floor = 2, Capacity = 8, CurrentOccupancy = 0, PricePerMonth = 600000, ElectricityPricePerUnit = 3200, WaterPricePerUnit = 14000, Status = RoomStatus.Available, Description = "Phòng rộng, phù hợp nhóm đông." }
            };

            await context.Rooms.AddRangeAsync(sampleRooms);
            await context.SaveChangesAsync();
        }
    }
}

