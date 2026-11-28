using System;
using System.Web.Mvc;
using ChamSocThuCung.Services;

namespace ChamSocThuCung.Areas.Admin.Controllers
{
    public class DonController : AdminBaseController
    {
        private readonly DatLichService _datLichService;

        public DonController()
        {
            _datLichService = new DatLichService(db);
        }

        public ActionResult Index(DateTime? ngay, byte? trangThai, string tuKhoa, int trang = 1)
        {
            ViewBag.Ngay = ngay.HasValue ? ngay.Value.ToString("yyyy-MM-dd") : "";
            ViewBag.TrangThai = trangThai;
            ViewBag.TuKhoa = tuKhoa;

            var model = _datLichService.LayDanhSachDonAdmin(ngay, trangThai, tuKhoa, trang);
            return View(model);
        }

        public ActionResult ChiTiet(int id)
        {
            var don = _datLichService.LayChiTietDonAdmin(id);
            if (don == null) return HttpNotFound();
            return View(don);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult BatDau(int id)
        {
            var kq = _datLichService.BatDauDon(id);
            if (!kq.ThanhCong) return HttpNotFound();

            TempData["ThanhCong"] = "Đã chuyển đơn #" + id + " sang trạng thái Đang thực hiện.";
            return RedirectToAction("ChiTiet", new { id = id });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult HoanThanh(int id)
        {
            var kq = _datLichService.HoanThanhDon(id);
            if (!kq.ThanhCong) return HttpNotFound();

            TempData["ThanhCong"] = "Đã hoàn thành đơn #" + id + " (đã thu tiền mặt).";
            return RedirectToAction("ChiTiet", new { id = id });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Huy(int id, string lyDo)
        {
            if (string.IsNullOrWhiteSpace(lyDo))
            {
                TempData["Loi"] = "Quản trị viên bắt buộc phải nhập lý do hủy đơn.";
                return RedirectToAction("ChiTiet", new { id = id });
            }

            var kq = _datLichService.HuyDonAdmin(id, lyDo);
            if (!kq.ThanhCong)
            {
                TempData["Loi"] = kq.Loi;
                return RedirectToAction("ChiTiet", new { id = id });
            }

            TempData["ThanhCong"] = "Đã hủy đơn #" + id + ". Khung giờ đã được giải phóng.";
            return RedirectToAction("ChiTiet", new { id = id });
        }
    }
}
