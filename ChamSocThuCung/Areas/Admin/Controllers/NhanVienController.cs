using System.Web.Mvc;
using ChamSocThuCung.Models.ViewModels;
using ChamSocThuCung.Services;

namespace ChamSocThuCung.Areas.Admin.Controllers
{
    public class NhanVienController : AdminBaseController
    {
        private readonly NhanVienService _nhanVienService;

        public NhanVienController()
        {
            _nhanVienService = new NhanVienService(db);
        }

        public ActionResult Index(string tuKhoa, bool? hoatDong, int trang = 1)
        {
            ViewBag.TuKhoa = tuKhoa;
            ViewBag.HoatDong = hoatDong;

            var model = _nhanVienService.LayDanhSachAdmin(tuKhoa, hoatDong, trang);
            return View(model);
        }

        public ActionResult Them()
        {
            return View(new NhanVienVM { HoatDong = true, NamKinhNghiem = 1 });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Them(NhanVienVM vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var kq = _nhanVienService.Them(vm);
            if (!kq.ThanhCong)
            {
                ModelState.AddModelError("", kq.Loi);
                return View(vm);
            }

            TempData["ThanhCong"] = "Đã thêm nhân viên mới thành công.";
            return RedirectToAction("Index");
        }

        public ActionResult Sua(int id)
        {
            var nv = _nhanVienService.LayTheoMa(id);
            if (nv == null) return HttpNotFound();

            var vm = new NhanVienVM
            {
                MaNhanVien = nv.MaNhanVien,
                HoTen = nv.HoTen,
                SoDienThoai = nv.SoDienThoai,
                ChuyenMon = nv.ChuyenMon,
                NamKinhNghiem = nv.NamKinhNghiem,
                HoatDong = nv.HoatDong
            };
            return View(vm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Sua(NhanVienVM vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var kq = _nhanVienService.Sua(vm);
            if (!kq.ThanhCong)
            {
                ModelState.AddModelError("", kq.Loi);
                return View(vm);
            }

            TempData["ThanhCong"] = "Đã cập nhật hồ sơ nhân viên.";
            return RedirectToAction("Index");
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult DoiTrangThai(int id)
        {
            var kq = _nhanVienService.DoiTrangThai(id);
            if (!kq.ThanhCong)
            {
                TempData["Loi"] = kq.Loi;
            }
            else
            {
                TempData["ThanhCong"] = "Đã cập nhật trạng thái hoạt động nhân viên.";
            }
            return RedirectToAction("Index");
        }
    }
}
