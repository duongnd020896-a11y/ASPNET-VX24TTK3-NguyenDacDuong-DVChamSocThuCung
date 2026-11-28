using System.Web.Mvc;
using ChamSocThuCung.Models.ViewModels;
using ChamSocThuCung.Services;

namespace ChamSocThuCung.Areas.Admin.Controllers
{
    public class NguoiDungController : AdminBaseController
    {
        private readonly TaiKhoanService _taiKhoanService;

        public NguoiDungController()
        {
            _taiKhoanService = new TaiKhoanService(db);
        }

        public ActionResult Index(string tuKhoa, bool? hoatDong, int trang = 1)
        {
            ViewBag.TuKhoa = tuKhoa;
            ViewBag.HoatDong = hoatDong;

            var model = _taiKhoanService.LayDanhSachKhachHang(tuKhoa, hoatDong, trang);
            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Khoa(int id)
        {
            var kq = _taiKhoanService.KhoaMoKhoa(id, CurrentUserId);
            if (!kq.ThanhCong)
            {
                TempData["Loi"] = kq.Loi;
            }
            else
            {
                TempData["ThanhCong"] = "Đã cập nhật trạng thái hoạt động của tài khoản.";
            }
            return RedirectToAction("Index");
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult DatLaiMatKhau(DatLaiMatKhauHoVM vm)
        {
            if (!ModelState.IsValid)
            {
                TempData["Loi"] = "Mật khẩu tạm phải từ 8 ký tự trở lên, bao gồm cả chữ và số.";
                return RedirectToAction("Index");
            }

            var kq = _taiKhoanService.DatLaiMatKhauHo(vm.MaNguoiDung, vm.MatKhauTam);
            if (!kq.ThanhCong)
            {
                TempData["Loi"] = kq.Loi;
            }
            else
            {
                TempData["ThanhCong"] = "Đã đặt lại mật khẩu mới cho khách hàng.";
            }
            return RedirectToAction("Index");
        }
    }
}
