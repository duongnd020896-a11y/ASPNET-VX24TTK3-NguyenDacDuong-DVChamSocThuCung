using System.Web.Mvc;
using ChamSocThuCung.Models.ViewModels;
using ChamSocThuCung.Services;

namespace ChamSocThuCung.Controllers
{
    public class HomeController : BaseController
    {
        private readonly DichVuService _dichVuService;
        private readonly NhanVienService _nhanVienService;

        public HomeController()
        {
            _dichVuService = new DichVuService(db);
            _nhanVienService = new NhanVienService(db);
        }

        public ActionResult Index()
        {
            var vm = new TrangChuVM
            {
                DichVuNoiBat = _dichVuService.LayNoiBat(6),
                NhanVienTieuBieu = _nhanVienService.LayTieuBieu(3)
            };
            return View(vm);
        }
    }
}
