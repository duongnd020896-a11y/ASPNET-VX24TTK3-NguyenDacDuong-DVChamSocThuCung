using System.Collections.Generic;
using System.Linq;
using ChamSocThuCung.Helpers;
using ChamSocThuCung.Models;
using ChamSocThuCung.Models.ViewModels;

namespace ChamSocThuCung.Services
{
    public class NhanVienService
    {
        private readonly ChamSocThuCungDb _db;

        public NhanVienService(ChamSocThuCungDb db)
        {
            _db = db;
        }

        public List<NhanVien> LayTieuBieu(int soLuong = 3)
        {
            return _db.NhanVien.AsNoTracking()
                .Where(n => n.HoatDong)
                .OrderBy(n => n.MaNhanVien)
                .Take(soLuong)
                .ToList();
        }

        public DanhSachPhanTrang<NhanVien> LayDanhSachAdmin(string tuKhoa, bool? hoatDong, int trang)
        {
            var query = _db.NhanVien.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                var kw = tuKhoa.Trim();
                query = query.Where(n => n.HoTen.Contains(kw) || n.SoDienThoai.Contains(kw) || n.ChuyenMon.Contains(kw));
            }

            if (hoatDong.HasValue)
            {
                query = query.Where(n => n.HoatDong == hoatDong.Value);
            }

            int tong = query.Count();
            int page = trang < 1 ? 1 : trang;
            var items = query.OrderBy(n => n.MaNhanVien)
                .Skip((page - 1) * DanhSachPhanTrang<NhanVien>.KichThuocMacDinh)
                .Take(DanhSachPhanTrang<NhanVien>.KichThuocMacDinh)
                .ToList();

            return new DanhSachPhanTrang<NhanVien>(items, tong, page);
        }

        public NhanVien LayTheoMa(int id)
        {
            return _db.NhanVien.Find(id);
        }

        public KetQua Them(NhanVienVM vm)
        {
            var nv = new NhanVien
            {
                HoTen = vm.HoTen.Trim(),
                SoDienThoai = vm.SoDienThoai.Trim(),
                ChuyenMon = vm.ChuyenMon.Trim(),
                NamKinhNghiem = vm.NamKinhNghiem,
                HoatDong = vm.HoatDong
            };

            _db.NhanVien.Add(nv);
            _db.SaveChanges();
            return KetQua.Ok();
        }

        public KetQua Sua(NhanVienVM vm)
        {
            var nv = _db.NhanVien.Find(vm.MaNhanVien);
            if (nv == null) return KetQua.That("Không tìm thấy nhân viên.");

            nv.HoTen = vm.HoTen.Trim();
            nv.SoDienThoai = vm.SoDienThoai.Trim();
            nv.ChuyenMon = vm.ChuyenMon.Trim();
            nv.NamKinhNghiem = vm.NamKinhNghiem;
            nv.HoatDong = vm.HoatDong;

            _db.SaveChanges();
            return KetQua.Ok();
        }

        public KetQua DoiTrangThai(int id)
        {
            var nv = _db.NhanVien.Find(id);
            if (nv == null) return KetQua.That("Không tìm thấy nhân viên.");

            nv.HoatDong = !nv.HoatDong;
            _db.SaveChanges();
            return KetQua.Ok();
        }
    }
}
