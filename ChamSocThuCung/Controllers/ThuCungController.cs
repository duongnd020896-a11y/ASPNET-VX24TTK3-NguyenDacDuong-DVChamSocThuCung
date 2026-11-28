using System.Web.Mvc;
using ChamSocThuCung.Helpers;
using ChamSocThuCung.Models.ViewModels;
using ChamSocThuCung.Services;

namespace ChamSocThuCung.Controllers
{
    [PhanQuyen("KhachHang")]
    public class ThuCungController : BaseController
    {
        private readonly ThuCungService _thuCungService;

        public ThuCungController()
        {
            _thuCungService = new ThuCungService(db);
        }

        public ActionResult Index()
        {
            var ds = _thuCungService.LayTheoChuNuoi(CurrentUserId);
            return View(ds);
        }

        public ActionResult Them()
        {
            return View(new ThuCungVM { Loai = "Chó", GioiTinh = "Đực" });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Them(ThuCungVM vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var kq = _thuCungService.Them(CurrentUserId, vm);
            if (!kq.ThanhCong)
            {
                ModelState.AddModelError("", kq.Loi);
                return View(vm);
            }

            TempData["ThanhCong"] = "Đã thêm thú cưng mới thành công.";
            return RedirectToAction("Index");
        }

        public ActionResult Sua(int id)
        {
            var tc = _thuCungService.LayChiTiet(CurrentUserId, id);
            if (tc == null) return HttpNotFound();

            var vm = new ThuCungVM
            {
                MaThuCung = tc.MaThuCung,
                TenThuCung = tc.TenThuCung,
                Loai = tc.Loai,
                Giong = tc.Giong,
                GioiTinh = tc.GioiTinh,
                NgaySinh = tc.NgaySinh,
                MauLong = tc.MauLong,
                CanNang = tc.CanNang,
                GhiChu = tc.GhiChu
            };
            return View(vm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Sua(ThuCungVM vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var kq = _thuCungService.Sua(CurrentUserId, vm);
            if (!kq.ThanhCong)
            {
                ModelState.AddModelError("", kq.Loi);
                return View(vm);
            }

            TempData["ThanhCong"] = "Đã cập nhật hồ sơ thú cưng.";
            return RedirectToAction("Index");
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Xoa(int id)
        {
            var kq = _thuCungService.XoaMem(CurrentUserId, id);
            if (!kq.ThanhCong)
            {
                TempData["Loi"] = kq.Loi;
            }
            else
            {
                TempData["ThanhCong"] = "Đã xóa thú cưng khỏi danh sách.";
            }
            return RedirectToAction("Index");
        }
    }
}
