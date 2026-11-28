using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Caching;
using ChamSocThuCung.Helpers;
using ChamSocThuCung.Models;
using ChamSocThuCung.Models.ViewModels;

namespace ChamSocThuCung.Services
{
    public class TaiKhoanService
    {
        private readonly ChamSocThuCungDb _db;

        public TaiKhoanService(ChamSocThuCungDb db)
        {
            _db = db;
        }

        public static void KhoiTaoDuLieuMau()
        {
            using (var db = new ChamSocThuCungDb())
            {
                // 1. Seed tài khoản quản trị mặc định (Mục 7.4 PRD)
                var admin = db.NguoiDung.FirstOrDefault(x => x.VaiTro == "QuanTri");
                if (admin == null)
                {
                    admin = new NguoiDung
                    {
                        HoTen = "Quản trị viên",
                        Email = "admin@petcare.vn",
                        SoDienThoai = "0900000000",
                        VaiTro = "QuanTri",
                        DiaChi = "Trụ sở chính PetCare, Quận 1, TP.HCM",
                        MatKhauHash = MatKhauHelper.Bam("Admin@123"),
                        CauHoiBaoMat = "Tên thú cưng đầu tiên của bạn là gì?",
                        CauTraLoiHash = MatKhauHelper.Bam(ChuoiHelper.ChuanHoa("mimi")),
                        HoatDong = true,
                        NgayTao = DateTime.Now
                    };
                    db.NguoiDung.Add(admin);
                    db.SaveChanges();
                }

                // 2. Seed tài khoản khách hàng demo + thú cưng mẫu
                var khach = db.NguoiDung.FirstOrDefault(x => x.Email == "khach@petcare.vn");
                if (khach == null && !db.NguoiDung.Any(x => x.VaiTro == "KhachHang"))
                {
                    khach = new NguoiDung
                    {
                        HoTen = "Nguyễn Minh Anh",
                        Email = "khach@petcare.vn",
                        SoDienThoai = "0912345678",
                        VaiTro = "KhachHang",
                        DiaChi = "123 Lê Lợi, Quận 1, TP.HCM",
                        MatKhauHash = MatKhauHelper.Bam("Khach@123"),
                        CauHoiBaoMat = "Tên thú cưng đầu tiên của bạn là gì?",
                        CauTraLoiHash = MatKhauHelper.Bam(ChuoiHelper.ChuanHoa("lu")),
                        HoatDong = true,
                        NgayTao = DateTime.Now
                    };
                    db.NguoiDung.Add(khach);
                    db.SaveChanges();
                }

                if (khach != null && !db.ThuCung.Any(t => t.MaChuNuoi == khach.MaNguoiDung))
                {
                    var cho = new ThuCung
                    {
                        MaChuNuoi = khach.MaNguoiDung,
                        TenThuCung = "Lu",
                        Loai = "Chó",
                        Giong = "Poodle Toy",
                        GioiTinh = "Đực",
                        NgaySinh = new DateTime(2023, 5, 10),
                        MauLong = "Nâu đỏ",
                        CanNang = 4.5m,
                        GhiChu = "Hơi nhát với tiếng máy sấy lớn",
                        DaXoa = false
                    };
                    var meo = new ThuCung
                    {
                        MaChuNuoi = khach.MaNguoiDung,
                        TenThuCung = "Miu",
                        Loai = "Mèo",
                        Giong = "Mèo Anh lông ngắn",
                        GioiTinh = "Cái",
                        NgaySinh = new DateTime(2024, 2, 15),
                        MauLong = "Xám xanh",
                        CanNang = 3.2m,
                        GhiChu = "Hiền lành, thích chải lông nhẹ",
                        DaXoa = false
                    };
                    db.ThuCung.Add(cho);
                    db.ThuCung.Add(meo);
                    db.SaveChanges();
                }

                // 3. Seed một số đơn lịch sử (Hoàn thành / Đã hủy) để Thống kê có dữ liệu ban đầu
                if (!db.DonDatLich.Any() && khach != null)
                {
                    var thuCungs = db.ThuCung.Where(t => t.MaChuNuoi == khach.MaNguoiDung && !t.DaXoa).ToList();
                    var nhanViens = db.NhanVien.Where(n => n.HoatDong).OrderBy(n => n.MaNhanVien).ToList();
                    var khungGios = db.KhungGio.Where(k => k.HoatDong).OrderBy(k => k.MaKhungGio).ToList();
                    var dichVus = db.DichVu.Where(d => d.HoatDong).OrderBy(d => d.MaDichVu).ToList();

                    if (thuCungs.Count > 0 && nhanViens.Count > 0 && khungGios.Count > 0 && dichVus.Count >= 4)
                    {
                        int namHienTai = DateTime.Today.Year;
                        var ngay1 = new DateTime(namHienTai, 1, 15);
                        if (ngay1 > DateTime.Today) ngay1 = DateTime.Today.AddDays(-3);

                        var ngay2 = new DateTime(namHienTai, Math.Min(DateTime.Today.Month, 3), 10);
                        if (ngay2 > DateTime.Today) ngay2 = DateTime.Today.AddDays(-2);

                        var don1 = new DonDatLich
                        {
                            MaKhachHang = khach.MaNguoiDung,
                            MaThuCung = thuCungs[0].MaThuCung,
                            MaNhanVien = nhanViens[0].MaNhanVien,
                            MaKhungGio = khungGios[0].MaKhungGio,
                            NgayHen = ngay1,
                            DiaChiThucHien = khach.DiaChi ?? "123 Lê Lợi, Quận 1, TP.HCM",
                            SoDienThoaiLienHe = khach.SoDienThoai,
                            GhiChu = "Đơn mẫu hoàn thành",
                            TongTien = dichVus[0].Gia + dichVus[3].Gia,
                            TrangThai = TrangThaiDonHelper.HoanThanh,
                            NgayTao = ngay1.AddDays(-2)
                        };
                        don1.ChiTietDonDatLich.Add(new ChiTietDonDatLich { MaDichVu = dichVus[0].MaDichVu, DonGia = dichVus[0].Gia, ThoiLuongPhut = dichVus[0].ThoiLuongPhut });
                        don1.ChiTietDonDatLich.Add(new ChiTietDonDatLich { MaDichVu = dichVus[3].MaDichVu, DonGia = dichVus[3].Gia, ThoiLuongPhut = dichVus[3].ThoiLuongPhut });

                        var don2 = new DonDatLich
                        {
                            MaKhachHang = khach.MaNguoiDung,
                            MaThuCung = thuCungs.Count > 1 ? thuCungs[1].MaThuCung : thuCungs[0].MaThuCung,
                            MaNhanVien = nhanViens[Math.Min(1, nhanViens.Count - 1)].MaNhanVien,
                            MaKhungGio = khungGios[Math.Min(1, khungGios.Count - 1)].MaKhungGio,
                            NgayHen = ngay2,
                            DiaChiThucHien = khach.DiaChi ?? "123 Lê Lợi, Quận 1, TP.HCM",
                            SoDienThoaiLienHe = khach.SoDienThoai,
                            GhiChu = "Đơn mẫu hoàn thành",
                            TongTien = dichVus[2].Gia,
                            TrangThai = TrangThaiDonHelper.HoanThanh,
                            NgayTao = ngay2.AddDays(-1)
                        };
                        don2.ChiTietDonDatLich.Add(new ChiTietDonDatLich { MaDichVu = dichVus[2].MaDichVu, DonGia = dichVus[2].Gia, ThoiLuongPhut = dichVus[2].ThoiLuongPhut });

                        var donHuy = new DonDatLich
                        {
                            MaKhachHang = khach.MaNguoiDung,
                            MaThuCung = thuCungs[0].MaThuCung,
                            MaNhanVien = nhanViens[0].MaNhanVien,
                            MaKhungGio = khungGios[Math.Min(2, khungGios.Count - 1)].MaKhungGio,
                            NgayHen = DateTime.Today.AddDays(-1),
                            DiaChiThucHien = khach.DiaChi ?? "123 Lê Lợi, Quận 1, TP.HCM",
                            SoDienThoaiLienHe = khach.SoDienThoai,
                            GhiChu = "Đơn mẫu đã hủy",
                            TongTien = dichVus[1].Gia,
                            TrangThai = TrangThaiDonHelper.DaHuy,
                            LyDoHuy = "Khách thay đổi kế hoạch",
                            NgayTao = DateTime.Today.AddDays(-3)
                        };
                        donHuy.ChiTietDonDatLich.Add(new ChiTietDonDatLich { MaDichVu = dichVus[1].MaDichVu, DonGia = dichVus[1].Gia, ThoiLuongPhut = dichVus[1].ThoiLuongPhut });

                        db.DonDatLich.Add(don1);
                        db.DonDatLich.Add(don2);
                        db.DonDatLich.Add(donHuy);
                        db.SaveChanges();
                    }
                }
            }
        }

        public KetQua DangKy(DangKyVM vm)
        {
            var email = (vm.Email ?? "").Trim().ToLowerInvariant();
            if (_db.NguoiDung.Any(x => x.Email.ToLower() == email))
            {
                return KetQua.That("Email này đã được sử dụng. Vui lòng chọn email khác.");
            }

            var nd = new NguoiDung
            {
                HoTen = vm.HoTen.Trim(),
                Email = email,
                SoDienThoai = vm.SoDienThoai.Trim(),
                MatKhauHash = MatKhauHelper.Bam(vm.MatKhau),
                VaiTro = "KhachHang",
                DiaChi = string.IsNullOrWhiteSpace(vm.DiaChi) ? null : vm.DiaChi.Trim(),
                CauHoiBaoMat = vm.CauHoiBaoMat.Trim(),
                CauTraLoiHash = MatKhauHelper.Bam(ChuoiHelper.ChuanHoa(vm.CauTraLoiBaoMat)),
                HoatDong = true,
                NgayTao = DateTime.Now
            };

            _db.NguoiDung.Add(nd);
            _db.SaveChanges();
            return KetQua.Ok(nd.MaNguoiDung);
        }

        public NguoiDung XacThucDangNhap(string email, string matKhau)
        {
            var emailNorm = (email ?? "").Trim().ToLowerInvariant();
            var nd = _db.NguoiDung.FirstOrDefault(x => x.Email.ToLower() == emailNorm);
            if (nd == null || !nd.HoatDong) return null;
            if (!MatKhauHelper.KiemTra(matKhau, nd.MatKhauHash)) return null;
            return nd;
        }

        public string LayCauHoiBaoMat(string email)
        {
            var emailNorm = (email ?? "").Trim().ToLowerInvariant();
            var nd = _db.NguoiDung.AsNoTracking()
                .FirstOrDefault(x => x.Email.ToLower() == emailNorm && x.HoatDong);
            return nd != null ? nd.CauHoiBaoMat : CauHoiBaoMatHelper.CauHoiGiaCoDinh;
        }

        public KetQua XacMinhCauTraLoi(string email, string cauTraLoi, out int maNguoiDung)
        {
            maNguoiDung = 0;
            var emailNorm = (email ?? "").Trim().ToLowerInvariant();
            var key = "qmk_" + emailNorm;
            int soLanSai = HttpRuntime.Cache[key] as int? ?? 0;
            if (soLanSai >= 5)
            {
                return KetQua.That("Bạn đã nhập sai quá 5 lần. Vui lòng thử lại sau 15 phút.");
            }

            var nd = _db.NguoiDung.FirstOrDefault(x => x.Email.ToLower() == emailNorm && x.HoatDong);
            bool dung = nd != null && MatKhauHelper.KiemTra(ChuoiHelper.ChuanHoa(cauTraLoi), nd.CauTraLoiHash);

            if (!dung)
            {
                int lanSaiMoi = soLanSai + 1;
                HttpRuntime.Cache.Insert(
                    key,
                    lanSaiMoi,
                    null,
                    DateTime.Now.AddMinutes(15),
                    Cache.NoSlidingExpiration);
                if (lanSaiMoi >= 5)
                {
                    return KetQua.That("Câu trả lời bảo mật không đúng. Bạn đã nhập sai 5 lần, chức năng tạm khóa trong 15 phút.");
                }
                return KetQua.That("Câu trả lời bảo mật không đúng.");
            }

            HttpRuntime.Cache.Remove(key);
            maNguoiDung = nd.MaNguoiDung;
            return KetQua.Ok();
        }

        public KetQua DatLaiMatKhau(int maNguoiDung, string matKhauMoi)
        {
            var nd = _db.NguoiDung.Find(maNguoiDung);
            if (nd == null || !nd.HoatDong)
            {
                return KetQua.That("Tài khoản không tồn tại hoặc đang bị khóa.");
            }

            nd.MatKhauHash = MatKhauHelper.Bam(matKhauMoi);
            _db.SaveChanges();
            return KetQua.Ok();
        }

        public KetQua DoiMatKhau(int maNguoiDung, DoiMatKhauVM vm)
        {
            var nd = _db.NguoiDung.Find(maNguoiDung);
            if (nd == null) return KetQua.That("Không tìm thấy tài khoản.");

            if (!MatKhauHelper.KiemTra(vm.MatKhauCu, nd.MatKhauHash))
            {
                return KetQua.That("Mật khẩu hiện tại không đúng.");
            }

            nd.MatKhauHash = MatKhauHelper.Bam(vm.MatKhauMoi);
            _db.SaveChanges();
            return KetQua.Ok();
        }

        public HoSoVM LayHoSo(int maNguoiDung)
        {
            var nd = _db.NguoiDung.AsNoTracking().FirstOrDefault(x => x.MaNguoiDung == maNguoiDung);
            if (nd == null) return null;

            return new HoSoVM
            {
                Email = nd.Email,
                HoTen = nd.HoTen,
                SoDienThoai = nd.SoDienThoai,
                DiaChi = nd.DiaChi
            };
        }

        public KetQua CapNhatHoSo(int maNguoiDung, HoSoVM vm)
        {
            var nd = _db.NguoiDung.Find(maNguoiDung);
            if (nd == null) return KetQua.That("Không tìm thấy tài khoản.");

            nd.HoTen = vm.HoTen.Trim();
            nd.SoDienThoai = vm.SoDienThoai.Trim();
            nd.DiaChi = string.IsNullOrWhiteSpace(vm.DiaChi) ? null : vm.DiaChi.Trim();
            _db.SaveChanges();
            return KetQua.Ok();
        }

        public DanhSachPhanTrang<NguoiDung> LayDanhSachKhachHang(string tuKhoa, bool? hoatDong, int trang)
        {
            var query = _db.NguoiDung.AsNoTracking().Where(x => x.VaiTro == "KhachHang");

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                var kw = tuKhoa.Trim();
                query = query.Where(x => x.HoTen.Contains(kw) || x.Email.Contains(kw) || x.SoDienThoai.Contains(kw));
            }

            if (hoatDong.HasValue)
            {
                query = query.Where(x => x.HoatDong == hoatDong.Value);
            }

            int tong = query.Count();
            int page = trang < 1 ? 1 : trang;
            var items = query.OrderByDescending(x => x.MaNguoiDung)
                .Skip((page - 1) * DanhSachPhanTrang<NguoiDung>.KichThuocMacDinh)
                .Take(DanhSachPhanTrang<NguoiDung>.KichThuocMacDinh)
                .ToList();

            return new DanhSachPhanTrang<NguoiDung>(items, tong, page);
        }

        public KetQua KhoaMoKhoa(int id, int maQuanTriHienTai)
        {
            if (id == maQuanTriHienTai)
            {
                return KetQua.That("Không thể tự khóa tài khoản của chính mình.");
            }

            var nd = _db.NguoiDung.Find(id);
            if (nd == null) return KetQua.That("Không tìm thấy người dùng.");

            nd.HoatDong = !nd.HoatDong;
            _db.SaveChanges();
            return KetQua.Ok();
        }

        public KetQua DatLaiMatKhauHo(int id, string matKhauTam)
        {
            var nd = _db.NguoiDung.Find(id);
            if (nd == null) return KetQua.That("Không tìm thấy người dùng.");
            if (nd.VaiTro != "KhachHang") return KetQua.That("Chỉ hỗ trợ đặt lại mật khẩu hộ cho tài khoản khách hàng.");

            nd.MatKhauHash = MatKhauHelper.Bam(matKhauTam);
            _db.SaveChanges();
            return KetQua.Ok();
        }
    }
}
