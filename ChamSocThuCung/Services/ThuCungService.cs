using System.Collections.Generic;
using System.Linq;
using ChamSocThuCung.Helpers;
using ChamSocThuCung.Models;
using ChamSocThuCung.Models.ViewModels;

namespace ChamSocThuCung.Services
{
    public class ThuCungService
    {
        private readonly ChamSocThuCungDb _db;

        public ThuCungService(ChamSocThuCungDb db)
        {
            _db = db;
        }

        public List<ThuCung> LayTheoChuNuoi(int maChuNuoi)
        {
            return _db.ThuCung.AsNoTracking()
                .Where(t => t.MaChuNuoi == maChuNuoi && !t.DaXoa)
                .OrderByDescending(t => t.MaThuCung)
                .ToList();
        }

        public ThuCung LayChiTiet(int maChuNuoi, int id)
        {
            return _db.ThuCung.AsNoTracking()
                .FirstOrDefault(t => t.MaThuCung == id && t.MaChuNuoi == maChuNuoi && !t.DaXoa);
        }

        public KetQua Them(int maChuNuoi, ThuCungVM vm)
        {
            var tc = new ThuCung
            {
                MaChuNuoi = maChuNuoi,
                TenThuCung = vm.TenThuCung.Trim(),
                Loai = vm.Loai,
                Giong = string.IsNullOrWhiteSpace(vm.Giong) ? null : vm.Giong.Trim(),
                GioiTinh = string.IsNullOrWhiteSpace(vm.GioiTinh) ? null : vm.GioiTinh,
                NgaySinh = vm.NgaySinh,
                MauLong = string.IsNullOrWhiteSpace(vm.MauLong) ? null : vm.MauLong.Trim(),
                CanNang = vm.CanNang,
                GhiChu = string.IsNullOrWhiteSpace(vm.GhiChu) ? null : vm.GhiChu.Trim(),
                DaXoa = false
            };

            _db.ThuCung.Add(tc);
            _db.SaveChanges();
            return KetQua.Ok();
        }

        public KetQua Sua(int maChuNuoi, ThuCungVM vm)
        {
            var tc = _db.ThuCung.FirstOrDefault(t => t.MaThuCung == vm.MaThuCung && t.MaChuNuoi == maChuNuoi && !t.DaXoa);
            if (tc == null) return KetQua.That("Không tìm thấy thú cưng.");

            tc.TenThuCung = vm.TenThuCung.Trim();
            tc.Loai = vm.Loai;
            tc.Giong = string.IsNullOrWhiteSpace(vm.Giong) ? null : vm.Giong.Trim();
            tc.GioiTinh = string.IsNullOrWhiteSpace(vm.GioiTinh) ? null : vm.GioiTinh;
            tc.NgaySinh = vm.NgaySinh;
            tc.MauLong = string.IsNullOrWhiteSpace(vm.MauLong) ? null : vm.MauLong.Trim();
            tc.CanNang = vm.CanNang;
            tc.GhiChu = string.IsNullOrWhiteSpace(vm.GhiChu) ? null : vm.GhiChu.Trim();

            _db.SaveChanges();
            return KetQua.Ok();
        }

        public KetQua XoaMem(int maChuNuoi, int id)
        {
            var tc = _db.ThuCung.FirstOrDefault(t => t.MaThuCung == id && t.MaChuNuoi == maChuNuoi && !t.DaXoa);
            if (tc == null) return KetQua.That("Không tìm thấy thú cưng.");

            bool dangCoDon = _db.DonDatLich.Any(d =>
                d.MaThuCung == id
                && (d.TrangThai == TrangThaiDonHelper.DaDat || d.TrangThai == TrangThaiDonHelper.DangThucHien));
            if (dangCoDon)
            {
                return KetQua.That("Không thể xóa thú cưng đang có đơn đặt lịch chưa hoàn thành.");
            }

            tc.DaXoa = true;
            _db.SaveChanges();
            return KetQua.Ok();
        }
    }
}
