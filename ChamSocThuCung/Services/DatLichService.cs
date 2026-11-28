using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using System.Linq;
using ChamSocThuCung.Helpers;
using ChamSocThuCung.Models;
using ChamSocThuCung.Models.ViewModels;

namespace ChamSocThuCung.Services
{
    public class KhungGioTrongItem
    {
        public int MaKhungGio { get; set; }
        public string TenKhungGio { get; set; }
        public bool Con { get; set; }
    }

    public class DatLichService
    {
        private readonly ChamSocThuCungDb _db;

        public const int SoDonDangChoToiDa = 3;
        public const int TongThoiLuongToiDaPhut = 120;
        public const int GioToiThieuTruocHen = 3;
        public const int SoNgayDatToiDa = 14;

        public DatLichService()
        {
        }

        public DatLichService(ChamSocThuCungDb db)
        {
            _db = db;
        }

        public bool KhungGioHopLe(DateTime ngay, KhungGio k)
        {
            if (k == null || !k.HoatDong) return false;
            var gioHen = ngay.Date + k.GioBatDau;
            return ngay.Date >= DateTime.Today
                && ngay.Date <= DateTime.Today.AddDays(SoNgayDatToiDa)
                && gioHen >= DateTime.Now.AddHours(GioToiThieuTruocHen);
        }

        public int ChonNhanVien(ChamSocThuCungDb db, DateTime ngay, int maKhungGio)
        {
            var ngayDate = ngay.Date;
            var ban = db.DonDatLich
                .Where(d => d.NgayHen == ngayDate
                    && d.MaKhungGio == maKhungGio
                    && (d.TrangThai == TrangThaiDonHelper.DaDat || d.TrangThai == TrangThaiDonHelper.DangThucHien))
                .Select(d => d.MaNhanVien)
                .ToList();

            var ranh = db.NhanVien
                .Where(n => n.HoatDong && !ban.Contains(n.MaNhanVien))
                .Select(n => n.MaNhanVien)
                .ToList();

            if (ranh.Count == 0) return 0;

            var tai = db.DonDatLich
                .Where(d => d.NgayHen == ngayDate && d.TrangThai != TrangThaiDonHelper.DaHuy)
                .GroupBy(d => d.MaNhanVien)
                .Select(g => new { Ma = g.Key, SoDon = g.Count() })
                .ToList();

            return ranh
                .OrderBy(ma => tai.Where(t => t.Ma == ma).Select(t => t.SoDon).FirstOrDefault())
                .ThenBy(ma => ma)
                .First();
        }

        public List<KhungGioTrongItem> LayKhungGioTrong(DateTime ngay)
        {
            var dsKhung = _db.KhungGio.AsNoTracking()
                .Where(k => k.HoatDong)
                .OrderBy(k => k.GioBatDau)
                .ToList();

            var ketQua = new List<KhungGioTrongItem>();
            foreach (var k in dsKhung)
            {
                bool con = KhungGioHopLe(ngay, k) && ChonNhanVien(_db, ngay.Date, k.MaKhungGio) != 0;
                ketQua.Add(new KhungGioTrongItem
                {
                    MaKhungGio = k.MaKhungGio,
                    TenKhungGio = k.TenKhungGio,
                    Con = con
                });
            }
            return ketQua;
        }

        public KetQua TaoDon(int maKh, DatLichVM vm)
        {
            if (vm == null || !vm.MaThuCung.HasValue)
            {
                return KetQua.That("Vui lòng chọn thú cưng.");
            }

            if (vm.MaDichVus == null || vm.MaDichVus.Count == 0)
            {
                return KetQua.That("Vui lòng chọn ít nhất 1 dịch vụ.");
            }

            if (!vm.MaKhungGio.HasValue)
            {
                return KetQua.That("Vui lòng chọn khung giờ hẹn.");
            }

            var ngay = vm.NgayHen.Date;
            if (ngay < DateTime.Today || ngay > DateTime.Today.AddDays(SoNgayDatToiDa))
            {
                return KetQua.That("Ngày hẹn phải từ hôm nay đến tối đa 14 ngày sau.");
            }

            var khungGio = _db.KhungGio.AsNoTracking()
                .FirstOrDefault(k => k.MaKhungGio == vm.MaKhungGio.Value && k.HoatDong);
            if (khungGio == null || !KhungGioHopLe(ngay, khungGio))
            {
                return KetQua.That("Khung giờ không hợp lệ hoặc phải cách hiện tại ít nhất 3 giờ.");
            }

            int soDonDangCho = _db.DonDatLich.Count(d =>
                d.MaKhachHang == maKh
                && (d.TrangThai == TrangThaiDonHelper.DaDat || d.TrangThai == TrangThaiDonHelper.DangThucHien));
            if (soDonDangCho >= SoDonDangChoToiDa)
            {
                return KetQua.That("Bạn chỉ được có tối đa 3 đơn đang chờ hoặc đang thực hiện cùng lúc.");
            }

            var thuCung = _db.ThuCung.AsNoTracking()
                .FirstOrDefault(t => t.MaThuCung == vm.MaThuCung.Value && t.MaChuNuoi == maKh && !t.DaXoa);
            if (thuCung == null)
            {
                return KetQua.That("Thú cưng không hợp lệ.");
            }

            var ids = vm.MaDichVus.Distinct().ToList();
            var dichVus = _db.DichVu.AsNoTracking()
                .Where(d => ids.Contains(d.MaDichVu) && d.HoatDong)
                .ToList();
            if (dichVus.Count != ids.Count)
            {
                return KetQua.That("Có dịch vụ không tồn tại hoặc đã ngừng phục vụ.");
            }

            bool khongPhuHop = dichVus.Any(d =>
                d.LoaiThuCungApDung != "Tất cả" && d.LoaiThuCungApDung != thuCung.Loai);
            if (khongPhuHop)
            {
                return KetQua.That("Có dịch vụ không phù hợp với loại thú cưng đã chọn.");
            }

            int tongThoiLuong = dichVus.Sum(d => d.ThoiLuongPhut);
            if (tongThoiLuong > TongThoiLuongToiDaPhut)
            {
                return KetQua.That("Tổng thời lượng các dịch vụ vượt quá 120 phút (1 khung giờ). Vui lòng bỏ bớt hoặc tách thành đơn khác.");
            }

            for (int lan = 0; lan < 3; lan++)
            {
                try
                {
                    return ThuDat(maKh, vm);
                }
                catch (DbUpdateException ex) when (LaTrungKhoa(ex))
                {
                    // Có người khác vừa đặt trùng nhân viên ở cùng ngày + khung giờ, thử lại nhân viên khác
                }
            }

            return KetQua.That("Hệ thống đang bận hoặc khung giờ vừa hết chỗ, vui lòng thử lại.");
        }

        private KetQua ThuDat(int maKh, DatLichVM vm)
        {
            using (var txDb = new ChamSocThuCungDb())
            using (var tran = txDb.Database.BeginTransaction())
            {
                var ngay = vm.NgayHen.Date;
                var maNv = ChonNhanVien(txDb, ngay, vm.MaKhungGio.Value);
                if (maNv == 0)
                {
                    return KetQua.That("Khung giờ vừa hết chỗ, vui lòng chọn khung giờ khác.");
                }

                var ids = vm.MaDichVus.Distinct().ToList();
                var dichVus = txDb.DichVu.Where(d => ids.Contains(d.MaDichVu) && d.HoatDong).ToList();
                if (dichVus.Count != ids.Count)
                {
                    return KetQua.That("Có dịch vụ không còn khả dụng.");
                }

                var thuCung = txDb.ThuCung.FirstOrDefault(t =>
                    t.MaThuCung == vm.MaThuCung.Value && t.MaChuNuoi == maKh && !t.DaXoa);
                if (thuCung == null)
                {
                    return KetQua.That("Thú cưng không hợp lệ.");
                }

                if (dichVus.Any(d => d.LoaiThuCungApDung != "Tất cả" && d.LoaiThuCungApDung != thuCung.Loai))
                {
                    return KetQua.That("Có dịch vụ không phù hợp với loại thú cưng đã chọn.");
                }

                int tongThoiLuong = dichVus.Sum(d => d.ThoiLuongPhut);
                if (tongThoiLuong > TongThoiLuongToiDaPhut)
                {
                    return KetQua.That("Tổng thời lượng các dịch vụ vượt quá 120 phút.");
                }

                var don = new DonDatLich
                {
                    MaKhachHang = maKh,
                    MaThuCung = vm.MaThuCung.Value,
                    MaNhanVien = maNv,
                    MaKhungGio = vm.MaKhungGio.Value,
                    NgayHen = ngay,
                    DiaChiThucHien = vm.DiaChi.Trim(),
                    SoDienThoaiLienHe = vm.SoDienThoaiLienHe.Trim(),
                    GhiChu = string.IsNullOrWhiteSpace(vm.GhiChu) ? null : vm.GhiChu.Trim(),
                    TongTien = dichVus.Sum(d => d.Gia),
                    TrangThai = TrangThaiDonHelper.DaDat,
                    NgayTao = DateTime.Now
                };

                foreach (var dv in dichVus)
                {
                    don.ChiTietDonDatLich.Add(new ChiTietDonDatLich
                    {
                        MaDichVu = dv.MaDichVu,
                        DonGia = dv.Gia,
                        ThoiLuongPhut = dv.ThoiLuongPhut
                    });
                }

                txDb.DonDatLich.Add(don);
                txDb.SaveChanges();
                tran.Commit();
                return KetQua.Ok(don.MaDon);
            }
        }

        private static bool LaTrungKhoa(DbUpdateException ex)
        {
            var sql = ex.GetBaseException() as SqlException;
            return sql != null && (sql.Number == 2601 || sql.Number == 2627);
        }

        public DanhSachPhanTrang<DonDatLich> LayDonCuaKhach(int maKh, byte? trangThai, int trang)
        {
            var query = _db.DonDatLich.AsNoTracking()
                .Include(d => d.ThuCung)
                .Include(d => d.KhungGio)
                .Include(d => d.NhanVien)
                .Include(d => d.ChiTietDonDatLich.Select(ct => ct.DichVu))
                .Where(d => d.MaKhachHang == maKh);

            if (trangThai.HasValue)
            {
                query = query.Where(d => d.TrangThai == trangThai.Value);
            }

            int tong = query.Count();
            int page = trang < 1 ? 1 : trang;
            var items = query
                .OrderByDescending(d => d.NgayTao)
                .ThenByDescending(d => d.MaDon)
                .Skip((page - 1) * DanhSachPhanTrang<DonDatLich>.KichThuocMacDinh)
                .Take(DanhSachPhanTrang<DonDatLich>.KichThuocMacDinh)
                .ToList();

            return new DanhSachPhanTrang<DonDatLich>(items, tong, page);
        }

        public DonDatLich LayChiTietDonCuaKhach(int maKh, int maDon)
        {
            return _db.DonDatLich.AsNoTracking()
                .Include(d => d.NguoiDung)
                .Include(d => d.ThuCung)
                .Include(d => d.NhanVien)
                .Include(d => d.KhungGio)
                .Include(d => d.ChiTietDonDatLich.Select(ct => ct.DichVu))
                .FirstOrDefault(d => d.MaDon == maDon && d.MaKhachHang == maKh);
        }

        public KetQua HuyDonKhachHang(int maKh, int maDon, string lyDo)
        {
            var don = _db.DonDatLich.Include(d => d.KhungGio)
                .FirstOrDefault(d => d.MaDon == maDon && d.MaKhachHang == maKh);
            if (don == null) return null;

            var gioHen = don.NgayHen.Date + don.KhungGio.GioBatDau;
            if (don.TrangThai != TrangThaiDonHelper.DaDat || gioHen - DateTime.Now < TimeSpan.FromHours(GioToiThieuTruocHen))
            {
                return KetQua.That("Đơn này không thể hủy (đã bắt đầu hoặc còn dưới 3 giờ trước giờ hẹn).");
            }

            don.TrangThai = TrangThaiDonHelper.DaHuy;
            don.LyDoHuy = string.IsNullOrWhiteSpace(lyDo) ? "Khách hàng yêu cầu hủy" : lyDo.Trim();
            _db.SaveChanges();
            return KetQua.Ok(don.MaDon);
        }

        public DanhSachPhanTrang<DonDatLich> LayDanhSachDonAdmin(DateTime? ngay, byte? trangThai, string tuKhoa, int trang)
        {
            var query = _db.DonDatLich.AsNoTracking()
                .Include(d => d.NguoiDung)
                .Include(d => d.ThuCung)
                .Include(d => d.NhanVien)
                .Include(d => d.KhungGio);

            if (ngay.HasValue)
            {
                var ngayDate = ngay.Value.Date;
                query = query.Where(d => d.NgayHen == ngayDate);
            }

            if (trangThai.HasValue)
            {
                query = query.Where(d => d.TrangThai == trangThai.Value);
            }

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                var kw = tuKhoa.Trim();
                int maDon;
                bool isId = int.TryParse(kw, out maDon);
                query = query.Where(d =>
                    (isId && d.MaDon == maDon)
                    || d.NguoiDung.HoTen.Contains(kw)
                    || d.SoDienThoaiLienHe.Contains(kw)
                    || d.ThuCung.TenThuCung.Contains(kw));
            }

            int tong = query.Count();
            int page = trang < 1 ? 1 : trang;
            var items = query
                .OrderByDescending(d => d.NgayHen)
                .ThenBy(d => d.KhungGio.GioBatDau)
                .ThenByDescending(d => d.MaDon)
                .Skip((page - 1) * DanhSachPhanTrang<DonDatLich>.KichThuocMacDinh)
                .Take(DanhSachPhanTrang<DonDatLich>.KichThuocMacDinh)
                .ToList();

            return new DanhSachPhanTrang<DonDatLich>(items, tong, page);
        }

        public DonDatLich LayChiTietDonAdmin(int id)
        {
            return _db.DonDatLich.AsNoTracking()
                .Include(d => d.NguoiDung)
                .Include(d => d.ThuCung)
                .Include(d => d.NhanVien)
                .Include(d => d.KhungGio)
                .Include(d => d.ChiTietDonDatLich.Select(ct => ct.DichVu))
                .FirstOrDefault(d => d.MaDon == id);
        }

        public KetQua BatDauDon(int id)
        {
            var don = _db.DonDatLich.Find(id);
            if (don == null || don.TrangThai != TrangThaiDonHelper.DaDat)
            {
                return KetQua.That("Chỉ có thể bắt đầu đơn đang ở trạng thái Đã đặt.");
            }

            don.TrangThai = TrangThaiDonHelper.DangThucHien;
            _db.SaveChanges();
            return KetQua.Ok(don.MaDon);
        }

        public KetQua HoanThanhDon(int id)
        {
            var don = _db.DonDatLich.Find(id);
            if (don == null || don.TrangThai != TrangThaiDonHelper.DangThucHien)
            {
                return KetQua.That("Chỉ có thể hoàn thành đơn đang ở trạng thái Đang thực hiện.");
            }

            don.TrangThai = TrangThaiDonHelper.HoanThanh;
            _db.SaveChanges();
            return KetQua.Ok(don.MaDon);
        }

        public KetQua HuyDonAdmin(int id, string lyDo)
        {
            if (string.IsNullOrWhiteSpace(lyDo))
            {
                return KetQua.That("Quản trị viên bắt buộc phải nhập lý do hủy đơn.");
            }

            var don = _db.DonDatLich.Find(id);
            if (don == null || (don.TrangThai != TrangThaiDonHelper.DaDat && don.TrangThai != TrangThaiDonHelper.DangThucHien))
            {
                return KetQua.That("Chỉ có thể hủy đơn ở trạng thái Đã đặt hoặc Đang thực hiện.");
            }

            don.TrangThai = TrangThaiDonHelper.DaHuy;
            don.LyDoHuy = lyDo.Trim();
            _db.SaveChanges();
            return KetQua.Ok(don.MaDon);
        }
    }
}
