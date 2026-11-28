using System.Web.Mvc;
using ChamSocThuCung.Helpers;
using ChamSocThuCung.Services;

namespace ChamSocThuCung.Controllers
{
    [PhanQuyen("KhachHang")]
    public class DonCuaToiController : BaseController
    {
        private readonly DatLichService _datLichService;

        public DonCuaToiController()
        {
            _datLichService = new DatLichService(db);
        }

        public ActionResult Index(byte? trangThai, int trang = 1)
        {
            ViewBag.TrangThai = trangThai;
            var ds = _datLichService.LayDonCuaKhach(CurrentUserId, trangThai, trang);
            return View(ds);
        }

        public ActionResult ChiTiet(int id)
        {
            var don = _datLichService.LayChiTietDonCuaKhach(CurrentUserId, id);
            if (don == null) return HttpNotFound();
            return View(don);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Huy(int maDon, string lyDo)
        {
            var kq = _datLichService.HuyDonKhachHang(CurrentUserId, maDon, lyDo);
            if (kq == null) return HttpNotFound();

            if (!kq.ThanhCong)
            {
                TempData["Loi"] = kq.Loi;
                return RedirectToAction("ChiTiet", new { id = maDon });
            }

            TempData["ThanhCong"] = "Đã hủy đơn #" + maDon + ". Khung giờ đã được giải phóng.";
            return RedirectToAction("Index");
        }
    }
}
