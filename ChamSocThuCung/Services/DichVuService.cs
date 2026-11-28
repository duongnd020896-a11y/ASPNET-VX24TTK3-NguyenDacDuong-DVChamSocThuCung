using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using ChamSocThuCung.Helpers;
using ChamSocThuCung.Models;
using ChamSocThuCung.Models.ViewModels;

namespace ChamSocThuCung.Services
{
    public class DichVuService
    {
        private readonly ChamSocThuCungDb _db;

        public DichVuService(ChamSocThuCungDb db)
        {
            _db = db;
        }

        public List<DichVu> LayNoiBat(int soLuong = 6)
        {
            return _db.DichVu.AsNoTracking()
                .Where(d => d.HoatDong)
                .OrderBy(d => d.MaDichVu)
                .Take(soLuong)
                .ToList();
        }

        public DanhSachPhanTrang<DichVu> LayDanhSachCongKhai(string tuKhoa, string loaiDichVu, string loaiThuCung, int trang)
        {
            var query = _db.DichVu.AsNoTracking().Where(d => d.HoatDong);

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                var kw = tuKhoa.Trim();
                query = query.Where(d => d.TenDichVu.Contains(kw) || (d.MoTa != null && d.MoTa.Contains(kw)));
            }

            if (!string.IsNullOrWhiteSpace(loaiDichVu))
            {
                query = query.Where(d => d.LoaiDichVu == loaiDichVu);
            }

            if (!string.IsNullOrWhiteSpace(loaiThuCung))
            {
                if (loaiThuCung == "Chó" || loaiThuCung == "Mèo")
                {
                    query = query.Where(d => d.LoaiThuCungApDung == loaiThuCung || d.LoaiThuCungApDung == "Tất cả");
                }
                else if (loaiThuCung == "Tất cả")
                {
                    query = query.Where(d => d.LoaiThuCungApDung == "Tất cả");
                }
            }

            int tong = query.Count();
            int page = trang < 1 ? 1 : trang;
            var items = query.OrderBy(d => d.MaDichVu)
                .Skip((page - 1) * DanhSachPhanTrang<DichVu>.KichThuocMacDinh)
                .Take(DanhSachPhanTrang<DichVu>.KichThuocMacDinh)
                .ToList();

            return new DanhSachPhanTrang<DichVu>(items, tong, page);
        }

        public DichVu LayChiTietCongKhai(int id)
        {
            return _db.DichVu.AsNoTracking().FirstOrDefault(d => d.MaDichVu == id && d.HoatDong);
        }

        public DanhSachPhanTrang<DichVu> LayDanhSachAdmin(string tuKhoa, string loaiDichVu, string loaiThuCung, bool? hoatDong, int trang)
        {
            var query = _db.DichVu.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                var kw = tuKhoa.Trim();
                query = query.Where(d => d.TenDichVu.Contains(kw) || d.LoaiDichVu.Contains(kw));
            }

            if (!string.IsNullOrWhiteSpace(loaiDichVu))
            {
                query = query.Where(d => d.LoaiDichVu == loaiDichVu);
            }

            if (!string.IsNullOrWhiteSpace(loaiThuCung))
            {
                query = query.Where(d => d.LoaiThuCungApDung == loaiThuCung);
            }

            if (hoatDong.HasValue)
            {
                query = query.Where(d => d.HoatDong == hoatDong.Value);
            }

            int tong = query.Count();
            int page = trang < 1 ? 1 : trang;
            var items = query.OrderByDescending(d => d.MaDichVu)
                .Skip((page - 1) * DanhSachPhanTrang<DichVu>.KichThuocMacDinh)
                .Take(DanhSachPhanTrang<DichVu>.KichThuocMacDinh)
                .ToList();

            return new DanhSachPhanTrang<DichVu>(items, tong, page);
        }

        public DichVu LayTheoMa(int id)
        {
            return _db.DichVu.Find(id);
        }

        public KetQua Them(DichVuVM vm, HttpServerUtilityBase server)
        {
            string duongDanAnh = LuuHinhAnh(vm.TepHinhAnh, vm.HinhAnh, server);
            var dv = new DichVu
            {
                TenDichVu = vm.TenDichVu.Trim(),
                LoaiDichVu = vm.LoaiDichVu.Trim(),
                MoTa = string.IsNullOrWhiteSpace(vm.MoTa) ? null : vm.MoTa.Trim(),
                LoaiThuCungApDung = vm.LoaiThuCungApDung,
                LuuYTruocKhiDat = string.IsNullOrWhiteSpace(vm.LuuYTruocKhiDat) ? null : vm.LuuYTruocKhiDat.Trim(),
                Gia = vm.Gia,
                ThoiLuongPhut = vm.ThoiLuongPhut,
                HinhAnh = string.IsNullOrWhiteSpace(duongDanAnh) ? "~/Content/patte/img/pricing-1.jpg" : duongDanAnh,
                HoatDong = vm.HoatDong
            };

            _db.DichVu.Add(dv);
            _db.SaveChanges();
            return KetQua.Ok();
        }

        public KetQua Sua(DichVuVM vm, HttpServerUtilityBase server)
        {
            var dv = _db.DichVu.Find(vm.MaDichVu);
            if (dv == null) return KetQua.That("Không tìm thấy dịch vụ.");

            string duongDanMoi = LuuHinhAnh(vm.TepHinhAnh, vm.HinhAnh, server);

            dv.TenDichVu = vm.TenDichVu.Trim();
            dv.LoaiDichVu = vm.LoaiDichVu.Trim();
            dv.MoTa = string.IsNullOrWhiteSpace(vm.MoTa) ? null : vm.MoTa.Trim();
            dv.LoaiThuCungApDung = vm.LoaiThuCungApDung;
            dv.LuuYTruocKhiDat = string.IsNullOrWhiteSpace(vm.LuuYTruocKhiDat) ? null : vm.LuuYTruocKhiDat.Trim();
            dv.Gia = vm.Gia;
            dv.ThoiLuongPhut = vm.ThoiLuongPhut;
            if (!string.IsNullOrWhiteSpace(duongDanMoi))
            {
                dv.HinhAnh = duongDanMoi;
            }
            dv.HoatDong = vm.HoatDong;

            _db.SaveChanges();
            return KetQua.Ok();
        }

        public KetQua DoiTrangThai(int id)
        {
            var dv = _db.DichVu.Find(id);
            if (dv == null) return KetQua.That("Không tìm thấy dịch vụ.");

            dv.HoatDong = !dv.HoatDong;
            _db.SaveChanges();
            return KetQua.Ok();
        }

        private string LuuHinhAnh(HttpPostedFileBase tep, string hinhAnhHienTai, HttpServerUtilityBase server)
        {
            if (tep != null && tep.ContentLength > 0 && server != null)
            {
                var ext = Path.GetExtension(tep.FileName)?.ToLowerInvariant();
                var hopLe = new[] { ".jpg", ".jpeg", ".png", ".webp" };
                if (hopLe.Contains(ext))
                {
                    var folder = server.MapPath("~/Content/uploads/dichvu");
                    if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
                    var fileName = "dv_" + Guid.NewGuid().ToString("N").Substring(0, 12) + ext;
                    var fullPath = Path.Combine(folder, fileName);
                    tep.SaveAs(fullPath);
                    return "~/Content/uploads/dichvu/" + fileName;
                }
            }
            return string.IsNullOrWhiteSpace(hinhAnhHienTai) ? null : hinhAnhHienTai.Trim();
        }
    }
}
