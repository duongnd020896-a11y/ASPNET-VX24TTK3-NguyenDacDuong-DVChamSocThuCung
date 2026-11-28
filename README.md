# Website Đặt Dịch Vụ Chăm Sóc Thú Cưng Tại Nhà (ASP.NET MVC 5)

Dự án xây dựng website đặt dịch vụ chăm sóc thú cưng tại nhà theo tài liệu PRD (`prd_mvc5.md`) bằng **ASP.NET MVC 5 trên .NET Framework 4.8**, sử dụng **Entity Framework 6**, **SQL Server**, **Forms Authentication**, **BCrypt.Net-Next**, **Bootstrap 5** và **jQuery**.

---

## 1. Kiến trúc & Cấu trúc thư mục

```text
d:\SUPPORT_FULL\ASP.NET MVC_5 Thu_cung\
├── ChamSocThuCung.sln                        # File Solution
├── README.md                                 # Tài liệu hướng dẫn cấu hình & chạy
├── Database\
│   └── Init_ChamSocThuCungMvc5Db.sql         # Script tạo CSDL ChamSocThuCungMvc (7 bảng + dữ liệu mẫu)
├── packages\                                 # Thư mục chứa gói NuGet sau khi restore
└── ChamSocThuCung\                           # Project ASP.NET MVC 5 (.NET Framework 4.8)
    ├── App_Start\                            # RouteConfig.cs, FilterConfig.cs
    ├── Areas\Admin\                          # Khu vực Quản trị (Area Admin)
    │   ├── AdminAreaRegistration.cs
    │   ├── Controllers\                      # AdminBase, Don, DichVu, NhanVien, NguoiDung, ThongKe
    │   └── Views\                            # _AdminLayout.cshtml (Sidebar trái) + Views quản lý
    ├── Controllers\                          # Base, Home, TaiKhoan, DichVu, ThuCung, DatLich, DonCuaToi
    ├── Models\                               # ChamSocThuCungDb, 7 Entity classes, ViewModels\
    ├── Services\                             # TaiKhoanService, DatLichService, ThuCungService, DichVuService, NhanVienService, ThongKeService
    ├── Helpers\                              # MatKhauHelper, ChuoiHelper, PhanQuyenAttribute, KetQua, DanhSachPhanTrang, CauHoiBaoMatHelper, TrangThaiDonHelper
    ├── Content\                              # patte\ (tài nguyên template), site-custom.css, admin.css, uploads\dichvu\
    ├── Views\                                # Giao diện người dùng Razor (.cshtml)
    ├── Global.asax(.cs)                      # Khởi tạo Area/Route, giải mã Forms Auth ticket, seed dữ liệu mẫu
    ├── packages.config                       # Danh sách NuGet packages (.NET Framework 4.8)
    └── Web.config                            # ConnectionStrings, Forms Auth, Assembly Binding Redirects
```

---

## 2. Cấu hình Cơ sở dữ liệu (SQL Server)

### Thiết lập lần đầu trên máy cài dự án

Máy chạy IIS Express cần kết nối được đến một SQL Server instance. Nếu Visual Studio dừng ở `KhoiTaoDuLieuMau()` với `EntityException`, hãy kiểm tra tên instance, quyền kết nối và việc khởi tạo cơ sở dữ liệu.

1. Mở PowerShell tại thư mục chứa `ChamSocThuCung.sln`. Kiểm tra các dịch vụ và instance đã cài:

   ```powershell
   Get-Service 'MSSQL*' -ErrorAction SilentlyContinue | Select-Object Name, Status
   sqllocaldb info
   ```

   `MSSQLSERVER` là instance mặc định (`.`). `MSSQL$SQLEXPRESS` tương ứng với `.\SQLEXPRESS`. Nếu `sqllocaldb info` liệt kê `MSSQLLocalDB`, có thể dùng `(localdb)\MSSQLLocalDB` với cùng tài khoản Windows đang chạy Visual Studio. Nếu máy chưa có Database Engine, cần cài SQL Server Express hoặc LocalDB trước.

2. Chạy **một** lệnh tương ứng với instance trên máy:

   ```powershell
   powershell.exe -NoProfile -ExecutionPolicy Bypass -File ".\Database\Setup-Database.ps1" -SqlInstance "."
   powershell.exe -NoProfile -ExecutionPolicy Bypass -File ".\Database\Setup-Database.ps1" -SqlInstance ".\SQLEXPRESS"
   powershell.exe -NoProfile -ExecutionPolicy Bypass -File ".\Database\Setup-Database.ps1" -SqlInstance "(localdb)\MSSQLLocalDB"
   ```

   Script dùng tài khoản kết nối trong `Web.config` (mặc định là tài khoản Windows hiện tại), tạo cơ sở dữ liệu nếu thiếu và lưu cấu hình sau khi chạy SQL thành công. Dùng tài khoản có quyền tạo cơ sở dữ liệu khi thiết lập lần đầu.

   Nếu script báo lỗi `Initial Catalog` hoặc ứng dụng yêu cầu mở sai tên cơ sở dữ liệu, chạy lệnh dưới đây để giữ SQL Server instance hiện tại và chuyển sang `ChamSocThuCungMvc`. Nếu chuỗi kết nối dùng `AttachDBFilename`, tùy chọn này chuyển sang cơ sở dữ liệu theo tên. Script lưu cấu hình sau khi chạy SQL thành công. Thuộc tính `name="ChamSocThuCungDb"` là tên cấu hình mà Entity Framework sử dụng.

   ```powershell
   powershell.exe -NoProfile -ExecutionPolicy Bypass -File ".\Database\Setup-Database.ps1" -UseProjectDatabase
   ```

   Nếu máy đã có dữ liệu cần giữ trong `ChamSocThuCungMvc5Db`, sao lưu và khôi phục bản sao thành `ChamSocThuCungMvc` trước khi chạy thiết lập theo tên mới.

3. Khi thấy `ChamSocThuCungMvc is ready`, dừng phiên debug đang mở rồi nhấn **F5**. Nếu vẫn lỗi, mở **View Details** trong hộp thoại lỗi của Visual Studio và xem `InnerException` sâu nhất. Lỗi kết nối server thường cần kiểm tra tên và trạng thái instance. Lỗi `Cannot open database` cần kiểm tra quyền và tên cơ sở dữ liệu. Lỗi `Invalid object name 'dbo.TK_NguoiDung'` cần kiểm tra script SQL đã chạy trên đúng instance.

### Thiết lập thủ công bằng SSMS

1. Kết nối bằng **SQL Server Management Studio (SSMS)** vào đúng instance mà ứng dụng sẽ dùng.
2. Mở và chạy toàn bộ nội dung file script:
   ```text
   Database\Init_ChamSocThuCungMvc5Db.sql
   ```
3. Script khởi tạo CSDL **`ChamSocThuCungMvc`** gồm 7 bảng chuẩn tiền tố (`TK_NguoiDung`, `TK_ThuCung`, `DM_DichVu`, `DM_NhanVien`, `DM_KhungGio`, `LH_DonDatLich`, `LH_ChiTietDonDatLich`), Filtered Unique Index `UX_LH_DonDatLich_NhanVien_Ngay_KhungGio` chống đặt trùng nhân viên và dữ liệu mẫu (5 khung giờ, 6 dịch vụ, 3 nhân viên).
4. Kiểm tra chuỗi kết nối trong `ChamSocThuCung\Web.config`:
   ```xml
   <connectionStrings>
     <add name="ChamSocThuCungDb"
          connectionString="Data Source=.;Initial Catalog=ChamSocThuCungMvc;Integrated Security=True;MultipleActiveResultSets=True;TrustServerCertificate=True"
          providerName="System.Data.SqlClient" />
   </connectionStrings>
   ```
   *(Nếu dùng SQL Server Express hoặc Named Instance khác `.`, hãy thay đổi `Data Source=...` cho phù hợp).*

---

## 3. Tài khoản mẫu dùng để kiểm thử (tự động seed khi khởi động)

Khi ứng dụng chạy lần đầu (`Application_Start` gọi `TaiKhoanService.KhoiTaoDuLieuMau()`), hệ thống tự động tạo các tài khoản mẫu sau nếu chưa có:

| Vai trò | Email | Mật khẩu | Câu hỏi & Câu trả lời bảo mật |
|---|---|---|---|
| **Quản trị (`QuanTri`)** | `admin@petcare.vn` | `Admin@123` | Tên thú cưng đầu tiên của bạn là gì? → `mimi` |
| **Khách hàng (`KhachHang`)** | `khach@petcare.vn` | `Khach@123` | Tên thú cưng đầu tiên của bạn là gì? → `lu` |

Tài khoản `khach@petcare.vn` có sẵn 2 hồ sơ thú cưng mẫu (**Lu** - Chó Poodle và **Miu** - Mèo Anh lông ngắn) cùng các đơn lịch sử ở trạng thái Hoàn thành / Đã hủy để kiểm thử ngay trang đặt lịch và thống kê doanh thu.

---

## 4. Hướng dẫn Build và Chạy Project

### Cách 1: Chạy bằng Visual Studio (2019 / 2022)
1. Mở file `ChamSocThuCung.sln` bằng Visual Studio.
2. Chuột phải vào Solution → **Restore NuGet Packages** (nếu cần).
3. Nhấn **Ctrl + Shift + B** để Build Solution.
4. Nhấn **F5** (hoặc **Ctrl + F5**) để khởi chạy trên IIS Express.

### Cách 2: Build và Chạy bằng dòng lệnh (Command Line / PowerShell)
1. Restore các gói NuGet (nếu chưa có thư mục `packages\`):
   ```powershell
   nuget.exe restore "ChamSocThuCung\packages.config" -PackagesDirectory "packages"
   ```
2. Build Solution bằng MSBuild:
   ```powershell
   dotnet msbuild "ChamSocThuCung.sln" /t:Rebuild /p:Configuration=Debug
   ```
3. Khởi chạy website bằng IIS Express (ví dụ trên cổng `5088`):
   ```powershell
   & "C:\Program Files\IIS Express\iisexpress.exe" /path:"d:\SUPPORT_FULL\ASP.NET MVC_5 Thu_cung\ChamSocThuCung" /port:5088
   ```
4. Mở trình duyệt truy cập: `http://localhost:5088/`

---

## 5. Các chức năng chính theo PRD

- **Chức năng chung (`TaiKhoanController`)**: Đăng ký, Đăng nhập (Forms Authentication + cookie HttpOnly + BCrypt), Đăng xuất, Quên mật khẩu qua câu hỏi bảo mật (không cần SMTP, khóa tạm 15 phút nếu sai 5 lần), Đổi mật khẩu, Cập nhật hồ sơ cá nhân.
- **Khách hàng (`Home`, `DichVu`, `ThuCung`, `DatLich`, `DonCuaToi`)**:
  - Tìm kiếm, lọc dịch vụ theo nhóm và loại thú cưng; xem chi tiết kèm lưu ý trước khi đặt.
  - Quản lý hồ sơ thú cưng (thêm, sửa, xóa mềm; tính tuổi từ ngày sinh).
  - Đặt lịch chăm sóc tại nhà: lọc dịch vụ phù hợp loại thú cưng, AJAX tải khung giờ còn trống theo ngày, kiểm tra tổng thời lượng ≤ 120 phút, giới hạn ≤ 3 đơn đang chờ, tự động phân công nhân viên rảnh ít việc nhất trong ngày với Transaction + Retry chống đặt trùng đồng thời.
  - Xem đơn của tôi, lọc theo trạng thái, xem nhân viên phụ trách, hủy đơn khi trạng thái *Đã đặt* và còn ≥ 3 giờ trước giờ hẹn.
- **Quản trị (`Areas/Admin`)**:
  - **Quản lý đơn (`/Admin/Don`)**: Lọc theo ngày/trạng thái/từ khóa; Bắt đầu (`0 → 1`), Hoàn thành thu tiền mặt (`1 → 2`), Hủy kèm lý do bắt buộc (`0/1 → 3`).
  - **Quản lý dịch vụ (`/Admin/DichVu`)**: Thêm, sửa, ẩn/hiện dịch vụ, upload hình ảnh.
  - **Quản lý nhân viên (`/Admin/NhanVien`)**: Thêm, sửa, ngưng/kích hoạt lại nhân viên.
  - **Quản lý người dùng (`/Admin/NguoiDung`)**: Xem danh sách khách hàng, khóa/mở khóa (chặn tự khóa chính mình), đặt lại mật khẩu tạm hộ khách.
  - **Thống kê doanh thu (`/Admin/ThongKe`)**: Chọn năm, hiển thị bảng số đơn hoàn thành và doanh thu 12 tháng kèm dòng tổng cả năm.
