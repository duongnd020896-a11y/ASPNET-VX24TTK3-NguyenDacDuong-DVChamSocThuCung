using System;
using System.Linq;
using System.Web.Mvc;
using ChamSocThuCung.Services;

namespace ChamSocThuCung.Areas.Admin.Controllers
{
    public class ThongKeController : AdminBaseController
    {
        private readonly ThongKeService _thongKeService;

        public ThongKeController()
        {
            _thongKeService = new ThongKeService(db);
        }

        public ActionResult Index(int? nam)
        {
            int namHienTai = DateTime.Today.Year;
            int n = nam ?? namHienTai;
            if (n < 2000 || n > namHienTai + 1) n = namHienTai;

            var model = _thongKeService.ThongKeDoanhThuTheoNam(n);

            ViewBag.Nam = n;
            ViewBag.NamHienTai = namHienTai;
            ViewBag.TongSoDon = model.Sum(m => m.SoDon);
            ViewBag.TongDoanhThu = model.Sum(m => m.DoanhThu);
            return View(model);
        }
    }
}
