using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using ChamSocThuCung.Helpers;
using ChamSocThuCung.Models.ViewModels;
using ChamSocThuCung.Services;

namespace ChamSocThuCung.Controllers
{
    [PhanQuyen("KhachHang")]
    public class DatLichController : BaseController
    {
        private readonly DatLichService _datLichService;
        private readonly ThuCungService _thuCungService;
        private readonly TaiKhoanService _taiKhoanService;

        public DatLichController()
        {
            _datLichService = new DatLichService(db);
            _thuCungService = new ThuCungService(db);
            _taiKhoanService = new TaiKhoanService(db);
        }

        public ActionResult Tao(int? maDichVu)
        {
            var hoSo = _taiKhoanService.LayHoSo(CurrentUserId);
            var vm = new DatLichVM
            {
                NgayHen = DateTime.Today,
                DiaChi = hoSo != null ? hoSo.DiaChi : "",
                SoDienThoaiLienHe = hoSo != null ? hoSo.SoDienThoai : "",
                MaDichVus = maDichVu.HasValue ? new List<int> { maDichVu.Value } : new List<int>()
            };
            NapDuLieuForm(vm);

            if (vm.DanhSachThuCung.Count > 0)
            {
                if (maDichVu.HasValue)
                {
                    var dv = vm.DanhSachDichVu.FirstOrDefault(d => d.MaDichVu == maDichVu.Value);
                    if (dv != null)
                    {
                        var tcPhuHop = vm.DanhSachThuCung.FirstOrDefault(t =>
                            dv.LoaiThuCungApDung == "Tất cả" || dv.LoaiThuCungApDung == t.Loai);
                        vm.MaThuCung = tcPhuHop != null ? tcPhuHop.MaThuCung : vm.DanhSachThuCung[0].MaThuCung;
                    }
                    else
                    {
                        vm.MaThuCung = vm.DanhSachThuCung[0].MaThuCung;
                    }
                }
                else
                {
                    vm.MaThuCung = vm.DanhSachThuCung[0].MaThuCung;
                }
            }

            return View(vm);
        }

        [HttpGet]
        public JsonResult LayKhungGio(DateTime? ngay)
        {
            var ngayChon = (ngay ?? DateTime.Today).Date;
            var ds = _datLichService.LayKhungGioTrong(ngayChon);
            return Json(ds, JsonRequestBehavior.AllowGet);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Tao(DatLichVM vm)
        {
            if (vm.MaDichVus == null) vm.MaDichVus = new List<int>();
            NapDuLieuForm(vm);

            if (!ModelState.IsValid) return View(vm);

            var kq = _datLichService.TaoDon(CurrentUserId, vm);
            if (!kq.ThanhCong)
            {
                ModelState.AddModelError("", kq.Loi);
                return View(vm);
            }

            return RedirectToAction("ThanhCong", new { id = kq.MaDon });
        }

        public ActionResult ThanhCong(int id)
        {
            var don = _datLichService.LayChiTietDonCuaKhach(CurrentUserId, id);
            if (don == null) return HttpNotFound();
            return View(don);
        }

        private void NapDuLieuForm(DatLichVM vm)
        {
            vm.DanhSachThuCung = _thuCungService.LayTheoChuNuoi(CurrentUserId);
            vm.DanhSachDichVu = db.DichVu.AsNoTracking()
                .Where(d => d.HoatDong)
                .OrderBy(d => d.MaDichVu)
                .ToList();
        }
    }
}
