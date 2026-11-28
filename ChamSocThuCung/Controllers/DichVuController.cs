using System.Web.Mvc;
using ChamSocThuCung.Services;

namespace ChamSocThuCung.Controllers
{
    public class DichVuController : BaseController
    {
        private readonly DichVuService _dichVuService;

        public DichVuController()
        {
            _dichVuService = new DichVuService(db);
        }

        public ActionResult Index(string tuKhoa, string loaiDichVu, string loaiThuCung, int trang = 1)
        {
            ViewBag.TuKhoa = tuKhoa;
            ViewBag.LoaiDichVu = loaiDichVu;
            ViewBag.LoaiThuCung = loaiThuCung;

            var model = _dichVuService.LayDanhSachCongKhai(tuKhoa, loaiDichVu, loaiThuCung, trang);
            return View(model);
        }

        public ActionResult ChiTiet(int id)
        {
            var dv = _dichVuService.LayChiTietCongKhai(id);
            if (dv == null) return HttpNotFound();
            return View(dv);
        }
    }
}
