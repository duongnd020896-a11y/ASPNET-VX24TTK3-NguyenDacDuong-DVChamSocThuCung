using System.Web.Mvc;
using ChamSocThuCung.Models.ViewModels;
using ChamSocThuCung.Services;

namespace ChamSocThuCung.Areas.Admin.Controllers
{
    public class DichVuController : AdminBaseController
    {
        private readonly DichVuService _dichVuService;

        public DichVuController()
        {
            _dichVuService = new DichVuService(db);
        }

        public ActionResult Index(string tuKhoa, string loaiDichVu, string loaiThuCung, bool? hoatDong, int trang = 1)
        {
            ViewBag.TuKhoa = tuKhoa;
            ViewBag.LoaiDichVu = loaiDichVu;
            ViewBag.LoaiThuCung = loaiThuCung;
            ViewBag.HoatDong = hoatDong;

            var model = _dichVuService.LayDanhSachAdmin(tuKhoa, loaiDichVu, loaiThuCung, hoatDong, trang);
            return View(model);
        }

        public ActionResult Them()
        {
            return View(new DichVuVM
            {
                LoaiDichVu = "Tắm",
                LoaiThuCungApDung = "Tất cả",
                ThoiLuongPhut = 60,
                HoatDong = true
            });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Them(DichVuVM vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var kq = _dichVuService.Them(vm, Server);
            if (!kq.ThanhCong)
            {
                ModelState.AddModelError("", kq.Loi);
                return View(vm);
            }

            TempData["ThanhCong"] = "Đã thêm dịch vụ mới thành công.";
            return RedirectToAction("Index");
        }

        public ActionResult Sua(int id)
        {
            var dv = _dichVuService.LayTheoMa(id);
            if (dv == null) return HttpNotFound();

            var vm = new DichVuVM
            {
                MaDichVu = dv.MaDichVu,
                TenDichVu = dv.TenDichVu,
                LoaiDichVu = dv.LoaiDichVu,
                MoTa = dv.MoTa,
                LoaiThuCungApDung = dv.LoaiThuCungApDung,
                LuuYTruocKhiDat = dv.LuuYTruocKhiDat,
                Gia = dv.Gia,
                ThoiLuongPhut = dv.ThoiLuongPhut,
                HinhAnh = dv.HinhAnh,
                HoatDong = dv.HoatDong
            };
            return View(vm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Sua(DichVuVM vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var kq = _dichVuService.Sua(vm, Server);
            if (!kq.ThanhCong)
            {
                ModelState.AddModelError("", kq.Loi);
                return View(vm);
            }

            TempData["ThanhCong"] = "Đã cập nhật dịch vụ thành công.";
            return RedirectToAction("Index");
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult DoiTrangThai(int id)
        {
            var kq = _dichVuService.DoiTrangThai(id);
            if (!kq.ThanhCong)
            {
                TempData["Loi"] = kq.Loi;
            }
            else
            {
                TempData["ThanhCong"] = "Đã cập nhật trạng thái hiển thị dịch vụ.";
            }
            return RedirectToAction("Index");
        }
    }
}
