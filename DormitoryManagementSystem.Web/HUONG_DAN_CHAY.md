# HƯỚNG DẪN CHẠY PROJECT HỆ THỐNG QUẢN LÝ KÝ TÚC XÁ

## 1. Công nghệ sử dụng

- C#
- ASP.NET Core MVC (.NET 8)
- Entity Framework Core
- SQL Server
- Visual Studio 2022

## 2. Cấu trúc thư mục chính

- `Controllers`
- `Models`
- `Views`
- `Services`
- `Repositories`
- `Data`
- `DTOs`
- `Areas/Admin`
- `wwwroot`
- `Migrations`
- `Database`

## 3. Tài khoản mẫu sau khi seed dữ liệu

- Admin
  - Username: `admin`
  - Password: `Admin@123`
- Student
  - Username: `sv001`
  - Password: `Student@123`

## 4. Các bước chạy trên Visual Studio 2022

### Bước 1: Mở solution

- Mở file `DormitoryManagementSystem.sln`

### Bước 2: Restore package

- Trong Visual Studio, chờ NuGet restore tự động
- Hoặc mở Terminal / Package Manager Console và chạy:

```powershell
dotnet restore
```

### Bước 3: Kiểm tra chuỗi kết nối SQL Server

Chuỗi kết nối hiện tại trong:

- `appsettings.json`
- `appsettings.Development.json`

Mặc định đang để:

```json
"DefaultConnection": "Server=.;Database=DormitoryManagementSystemDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True;Encrypt=False"
```

Nếu máy dùng LocalDB thì đổi sang:

```json
"DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=DormitoryManagementSystemDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
```

### Bước 4: Chạy migration

Project đã có sẵn migration `InitialCreate`.

Mở Package Manager Console và chạy:

```powershell
Update-Database
```

Hoặc dùng CLI:

```powershell
dotnet tool restore
dotnet ef database update
```

### Bước 5: Chạy project

- Nhấn `Ctrl + F5`
- Hoặc chọn IIS Express / Project và chạy trong Visual Studio

## 5. File database script

Script SQL đã được tạo sẵn tại:

- `Database/CreateDatabase.sql`

Bạn có thể mở file này bằng SQL Server Management Studio để tạo database thủ công nếu không muốn dùng migration.

## 6. Ghi chú quan trọng

- Nếu SQL Server dùng xác thực khác, hãy sửa lại `DefaultConnection`.
- Khi chạy lần đầu, hệ thống sẽ tự seed:
  - Role `Admin`
  - Role `Student`
  - tài khoản `admin`
  - tài khoản `sv001`
  - một số phòng mẫu

## 7. Thứ tự triển khai theo yêu cầu đề tài

1. Tạo project trên Visual Studio: đã có file solution và project MVC .NET 8
2. Cài package cần thiết: đã cấu hình trong `DormitoryManagementSystem.Web.csproj`
3. Thiết kế database: đã có entity, migration và script SQL
4. Viết Entity / Model: nằm trong thư mục `Models`
5. Viết DbContext: file `Data/ApplicationDbContext.cs`
6. Viết Repository: thư mục `Repositories`
7. Viết Service: thư mục `Services`
8. Viết Authentication + Authorization: `Program.cs`, `AccountController`, Identity model
9. Viết Controller: `Controllers` và `Areas/Admin/Controllers`
10. Viết View giao diện: `Views` và `Areas/Admin/Views`
11. Chạy migration: đã có migration, chỉ cần `Update-Database`
12. Chạy project: mở bằng Visual Studio và chạy
