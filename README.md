# Website Đặt Dịch Vụ Chăm Sóc Thú Cưng Tại Nhà (ASP.NET MVC 5)

Dự án xây dựng website đặt dịch vụ chăm sóc thú cưng tại nhà bằng **ASP.NET MVC 5 trên .NET Framework 4.8**, sử dụng **Entity Framework 6**, **SQL Server**, **Forms Authentication**, **BCrypt.Net-Next**, **Bootstrap 5** và **jQuery**.

---

## 1. Kiến trúc & Cấu trúc thư mục

```text
Thư mục dự án\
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

### Thiết lập lần đầu trên máy nhận dự án

1. Mở **SQL Server Management Studio (SSMS)** và kết nối vào SQL Server mà website sẽ dùng. Với SQL Server trên cùng máy, dùng tên instance đã cài, chẳng hạn `.`, `.\SQLEXPRESS` hoặc `(localdb)\MSSQLLocalDB`. Tài khoản chạy bước khởi tạo cần có quyền tạo cơ sở dữ liệu.
2. Mở và chạy toàn bộ tệp `Database\Init_ChamSocThuCungMvc5Db.sql`. Tệp tạo cơ sở dữ liệu **`ChamSocThuCungMvc`** với 7 bảng, chỉ mục chống trùng lịch nhân viên và dữ liệu mẫu về khung giờ, dịch vụ và nhân viên.
3. Mở `ChamSocThuCung\Web.config` và sửa `Data Source` trong kết nối có tên `ChamSocThuCungDb` thành đúng tên instance đã dùng ở bước 1. Giữ `Initial Catalog=ChamSocThuCungMvc`. Ví dụ dưới đây dùng instance mặc định trên máy hiện tại.
   ```xml
   <connectionStrings>
     <add name="ChamSocThuCungDb"
          connectionString="Data Source=.;Initial Catalog=ChamSocThuCungMvc;Integrated Security=True;MultipleActiveResultSets=True;TrustServerCertificate=True"
          providerName="System.Data.SqlClient" />
   </connectionStrings>
   ```

   Với `Integrated Security=True`, tài khoản Windows đang chạy Visual Studio cần có quyền truy cập cơ sở dữ liệu. Nếu thấy lỗi `Cannot open database`, kiểm tra tên cơ sở dữ liệu, tên instance và quyền đăng nhập. Nếu thấy `Invalid object name 'dbo.TK_NguoiDung'`, kiểm tra tệp SQL đã chạy trên đúng instance.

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

### Chạy bằng Visual Studio (2019 hoặc 2022)

Máy nhận dự án cần cài bộ công cụ phát triển ASP.NET và .NET Framework 4.8 trong Visual Studio.

1. Mở file `ChamSocThuCung.sln` bằng Visual Studio.
2. Nếu bản tải về thiếu thư mục `packages`, nhấp chuột phải vào Solution và chọn **Restore NuGet Packages**. Giữ tệp `ChamSocThuCung\packages.config` để NuGet khôi phục đúng phiên bản.
3. Nhấn **Ctrl + Shift + B** để Build Solution.
4. Chọn **IIS Express**, sau đó nhấn **F5** hoặc **Ctrl + F5**. Dùng địa chỉ trên thanh trình duyệt mà Visual Studio mở cho phiên chạy. Nếu trình duyệt chưa mở, xem địa chỉ website đang chạy trong biểu tượng IIS Express ở khay hệ thống.

### Build và chạy bằng dòng lệnh

Mở **Developer PowerShell for Visual Studio** tại thư mục chứa `ChamSocThuCung.sln`.

1. Nếu thiếu thư mục `packages` và máy đã có `nuget.exe`, khôi phục các gói dự án.
   ```powershell
   nuget.exe restore "ChamSocThuCung\packages.config" -PackagesDirectory "packages"
   ```
2. Build Solution bằng MSBuild của Visual Studio.
   ```powershell
   MSBuild.exe ".\ChamSocThuCung.sln" /t:Build /p:Configuration=Debug
   ```
3. Nhập một cổng còn trống trên máy khi được hỏi. Mở địa chỉ mà IIS Express hiển thị sau khi khởi động.
   ```powershell
   $petCareIis = Join-Path $env:ProgramFiles 'IIS Express\iisexpress.exe'
   $petCareProject = (Resolve-Path '.\ChamSocThuCung').Path
   $petCarePort = Read-Host 'Nhap cong con trong cho IIS Express'
   & $petCareIis "/path:$petCareProject" "/port:$petCarePort"
   ```

---

## 5. Các chức năng chính

- **Chức năng chung (`TaiKhoanController`)**: Đăng ký, Đăng nhập (Forms Authentication + cookie HttpOnly + BCrypt), Đăng xuất, Quên mật khẩu qua câu hỏi bảo mật (không cần SMTP, khóa tạm 15 phút nếu sai 5 lần), Đổi mật khẩu, Cập nhật hồ sơ cá nhân.
- **Khách hàng (`Home`, `DichVu`, `ThuCung`, `DatLich`, `DonCuaToi`)**:
  - Tìm kiếm, lọc dịch vụ theo nhóm và loại thú cưng; xem chi tiết kèm lưu ý trước khi đặt.
  - Quản lý hồ sơ thú cưng (thêm, sửa, xóa mềm; tính tuổi từ ngày sinh).
  - Đặt lịch chăm sóc tại nhà: lọc dịch vụ phù hợp loại thú cưng, AJAX tải khung giờ còn trống theo ngày, kiểm tra tổng thời lượng ≤ 120 phút, giới hạn ≤ 3 đơn đang chờ, tự động phân công nhân viên rảnh ít việc nhất trong ngày với Transaction + Retry chống đặt trùng đồng thời.
  - Xem đơn của tôi, lọc theo trạng thái, xem nhân viên phụ trách, hủy đơn khi trạng thái *Đã đặt* và còn ≥ 3 giờ trước giờ hẹn.
- **Quản trị (`Areas/Admin`)**:
  - **Quản lý đơn** cho phép lọc theo ngày, trạng thái hoặc từ khóa, bắt đầu đơn (`0 → 1`), đánh dấu hoàn thành sau khi thu tiền mặt (`1 → 2`) và hủy đơn có lý do (`0/1 → 3`).
  - **Quản lý dịch vụ** cho phép thêm, sửa, ẩn, hiển thị và tải lên hình ảnh dịch vụ.
  - **Quản lý nhân viên** cho phép thêm, sửa, ngưng hoạt động và kích hoạt lại nhân viên.
  - **Quản lý người dùng** cho phép xem danh sách khách hàng, khóa hoặc mở khóa tài khoản và đặt lại mật khẩu khách hàng. Hệ thống chặn quản trị viên tự khóa tài khoản.
  - **Thống kê doanh thu** hiển thị số đơn hoàn thành và doanh thu từng tháng kèm tổng cả năm đã chọn.
