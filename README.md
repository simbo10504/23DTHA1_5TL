
# 5TL Gym AI

Phần mềm quản lý phòng gym được xây dựng bằng ASP.NET Core MVC.

## Công nghệ sử dụng
- ASP.NET Core MVC
- Entity Framework Core
- SQL Server
- C#

## Chức năng chính
- Quản lý hội viên
- Quản lý gói tập
- Quản lý thanh toán
- Check-in
- Quản lý huấn luyện viên
- Quản lý lịch tập
- Thống kê

## Cách chạy dự án

1. Mở file GymAI.sln bằng Visual Studio hoặc mở thư mục dự án bằng VS Code.
2. Cấu hình chuỗi kết nối SQL Server trong appsettings.json.
3. Mở Terminal tại thư mục chứa file GymAI.csproj.
4. Chạy:

```bash
dotnet restore
dotnet build
dotnet run
```
