# GymAI V2 – Dark Premium / Orange

Phiên bản giao diện thứ hai của đồ án GymAI, được xây dựng từ source ZIP do người dùng cung cấp.

## 1. Phạm vi thay đổi

- Giữ nguyên ASP.NET Core MVC, .NET 8, EF Core, SQL Server, Models, Controllers, Services, DbContext và toàn bộ Migrations từ source gốc.
- Thay giao diện điều hướng chung bằng sidebar Dark Premium, thanh topbar, menu tài khoản và menu theo Role (Admin / PT / Member).
- Thêm CSS theme màu cam và JavaScript điều khiển sidebar trên màn hình nhỏ.
- Đồng bộ màu nhấn ở trang chủ, đăng nhập, đăng ký, Dashboard, Chatbot và Check-in.
- Làm mới các trang Thanh toán, Tạo thanh toán, Huấn luyện viên, Check-in thủ công.
- Bổ sung `Views/Package/Index.cshtml` vì `PackageController.Index()` đã trả về `View(packages)` nhưng source gốc chưa có View tương ứng.

## 2. Các file giao diện được thay đổi / thêm mới

- `GymAI/Views/Shared/_Layout.cshtml`
- `GymAI/wwwroot/css/gym-v2-premium.css` (mới)
- `GymAI/wwwroot/js/gym-v2-premium.js` (mới)
- `GymAI/Views/Package/Index.cshtml` (mới)
- `GymAI/Views/Payment/Index.cshtml`
- `GymAI/Views/Payment/Create.cshtml`
- `GymAI/Views/Trainers/Index.cshtml`
- `GymAI/Views/ManualCheckIn/Index.cshtml`
- `GymAI/wwwroot/css/home.css`
- `GymAI/Views/Account/Login.cshtml`
- `GymAI/Views/Account/Register.cshtml`
- `GymAI/Views/Admin/Dashboard.cshtml`
- `GymAI/Views/ChatBot/Index.cshtml`
- `GymAI/Views/CheckIn/Index.cshtml`

## 3. Mở và chạy bằng Visual Studio 2022

1. Giải nén thư mục `GymAI_V2`.
2. Mở file `GymAI.sln` bằng Visual Studio 2022.
3. Chọn project `GymAI` làm Startup Project.
4. Kiểm tra SQL Server/SQL Server Express đã chạy.
5. Mở `GymAI/appsettings.json`, sửa `ConnectionStrings:GymConnection` cho đúng tên SQL Server trên máy.
6. Chọn Build > Restore NuGet Packages.
7. Nếu database chưa được tạo hoặc còn migration chưa áp dụng, mở Tools > NuGet Package Manager > Package Manager Console, chọn Default project là `GymAI`, sau đó chạy `Update-Database`.
8. Nhấn F5 để chạy.

Connection string mặc định từ source gốc đang dùng SQL Server Express:

`Server=.\\SQLEXPRESS;Database=GymAI;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true`

Không xóa database hiện có. Không tạo migration mới chỉ để đổi giao diện.

## 4. Tài khoản demo theo logic source gốc

Trang đăng nhập gọi hàm tạo dữ liệu demo trong `AccountController`. Nếu database đáp ứng các điều kiện trong hàm seed, source hiện tại tạo/cập nhật các tài khoản:

- Admin: `admin` / `123`
- PT: `pt` / `123`
- Hội viên: `hoivien` / `123`

Đây là thông tin demo đang được ghi trong source gốc, không phải thông tin bảo mật để triển khai thật.

## 5. Kiểm tra và giới hạn đã biết

- Đã kiểm kê Controllers, Models, Views, Migrations; đối chiếu một số route điều hướng với tên Controller/action và bổ sung View Package còn thiếu.
- Đã kiểm tra cú pháp JSON cấu hình và JavaScript mới; kiểm tra cấu trúc CSS cơ bản.
- Không thể chạy `dotnet build` hoặc khởi động ứng dụng trong môi trường tạo gói này vì .NET SDK không được cài đặt. Vì vậy chưa thể xác nhận biên dịch/runtime trên máy người dùng; cần mở bằng Visual Studio 2022 để chạy kiểm thử cuối.
- Source gốc có thư viện QRCoder trong project nhưng chưa tìm thấy đoạn sử dụng QRCoder hoặc mã tạo QR trong các file C# được rà soát.
- Chatbot trong `ChatBotController` hiện dùng các nhánh điều kiện từ khóa và câu trả lời kịch bản; chưa thấy lời gọi LLM API trong controller này.
- Một số vấn đề nghiệp vụ/bảo mật tồn tại từ source gốc (ví dụ lưu mật khẩu dạng văn bản, kiểm tra quyền chưa đồng đều, fallback hội viên trong luồng check-in, số liệu mẫu trong Dashboard/chatbot). Không sửa các phần này trong bản giao diện V2 để tránh tự ý thay đổi nghiệp vụ; cần xử lý ở một đợt riêng trước khi triển khai thực tế.

## 6. Nguyên tắc bảo toàn

Bản V2 là một bản sao độc lập. Source ZIP ban đầu không bị ghi đè. Các thay đổi tập trung ở lớp giao diện; không chỉnh sửa schema database hoặc nội dung migration.
