using System;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using ChamSocThuCung.Helpers;
using ChamSocThuCung.Models.ViewModels;
using ChamSocThuCung.Services;

namespace ChamSocThuCung.Controllers
{
    public class TaiKhoanController : BaseController
    {
        private readonly TaiKhoanService _taiKhoanService;

        public TaiKhoanController()
        {
            _taiKhoanService = new TaiKhoanService(db);
        }

        [AllowAnonymous]
        public ActionResult DangKy()
        {
            if (User.Identity.IsAuthenticated) return RedirectToAction("Index", "Home");
            ViewBag.DanhSachCauHoi = CauHoiBaoMatHelper.TaoSelectList();
            return View(new DangKyVM());
        }

        [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
        public ActionResult DangKy(DangKyVM vm)
        {
            ViewBag.DanhSachCauHoi = CauHoiBaoMatHelper.TaoSelectList(vm.CauHoiBaoMat);
            if (!ModelState.IsValid) return View(vm);

            var kq = _taiKhoanService.DangKy(vm);
            if (!kq.ThanhCong)
            {
                ModelState.AddModelError("", kq.Loi);
                return View(vm);
            }

            TempData["ThanhCong"] = "Đăng ký tài khoản thành công! Vui lòng đăng nhập.";
            return RedirectToAction("DangNhap");
        }

        [AllowAnonymous]
        public ActionResult DangNhap(string returnUrl)
        {
            if (User.Identity.IsAuthenticated)
            {
                return User.IsInRole("QuanTri")
                    ? RedirectToAction("Index", "Don", new { area = "Admin" })
                    : RedirectToAction("Index", "Home");
            }
            ViewBag.ReturnUrl = returnUrl;
            return View(new DangNhapVM());
        }

        [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
        public ActionResult DangNhap(DangNhapVM vm, string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            if (!ModelState.IsValid) return View(vm);

            var nd = _taiKhoanService.XacThucDangNhap(vm.Email, vm.MatKhau);
            if (nd == null)
            {
                ModelState.AddModelError("", "Email hoặc mật khẩu không đúng, hoặc tài khoản đã bị khóa.");
                return View(vm);
            }

            var ticket = new FormsAuthenticationTicket(
                1,
                nd.MaNguoiDung.ToString(),
                DateTime.Now,
                DateTime.Now.AddMinutes(60),
                false,
                nd.VaiTro);

            var cookie = new HttpCookie(FormsAuthentication.FormsCookieName, FormsAuthentication.Encrypt(ticket))
            {
                HttpOnly = true
            };
            Response.Cookies.Add(cookie);
            Session["HoTen"] = nd.HoTen;

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return nd.VaiTro == "QuanTri"
                ? RedirectToAction("Index", "Don", new { area = "Admin" })
                : RedirectToAction("Index", "Home");
        }

        [Authorize, HttpPost, ValidateAntiForgeryToken]
        public ActionResult DangXuat()
        {
            FormsAuthentication.SignOut();
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Index", "Home");
        }

        [AllowAnonymous]
        public ActionResult QuenMatKhau()
        {
            if (User.Identity.IsAuthenticated) return RedirectToAction("Index", "Home");
            XoaSessionQuenMatKhau();
            return View(new QuenMatKhauVM());
        }

        [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
        public ActionResult QuenMatKhau(QuenMatKhauVM vm)
        {
            if (!ModelState.IsValid) return View(vm);

            Session["QMK_Email"] = vm.Email.Trim().ToLowerInvariant();
            Session.Remove("QMK_MaNguoiDung");
            Session.Remove("QMK_HetHan");
            return RedirectToAction("XacMinh");
        }

        [AllowAnonymous]
        public ActionResult XacMinh()
        {
            var email = Session["QMK_Email"] as string;
            if (string.IsNullOrEmpty(email)) return RedirectToAction("QuenMatKhau");

            var vm = new XacMinhVM
            {
                Email = email,
                CauHoiBaoMat = _taiKhoanService.LayCauHoiBaoMat(email)
            };
            return View(vm);
        }

        [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
        public ActionResult XacMinh(XacMinhVM vm)
        {
            var email = Session["QMK_Email"] as string;
            if (string.IsNullOrEmpty(email)) return RedirectToAction("QuenMatKhau");

            vm.Email = email;
            vm.CauHoiBaoMat = _taiKhoanService.LayCauHoiBaoMat(email);

            if (!ModelState.IsValid) return View(vm);

            int maNguoiDung;
            var kq = _taiKhoanService.XacMinhCauTraLoi(email, vm.CauTraLoi, out maNguoiDung);
            if (!kq.ThanhCong)
            {
                ModelState.AddModelError("", kq.Loi);
                return View(vm);
            }

            Session["QMK_MaNguoiDung"] = maNguoiDung;
            Session["QMK_HetHan"] = DateTime.Now.AddMinutes(10);
            return RedirectToAction("DatLaiMatKhau");
        }

        [AllowAnonymous]
        public ActionResult DatLaiMatKhau()
        {
            if (!SessionQuenMatKhauHopLe())
            {
                XoaSessionQuenMatKhau();
                TempData["Loi"] = "Phiên xác minh không hợp lệ hoặc đã hết hạn. Vui lòng thực hiện lại.";
                return RedirectToAction("QuenMatKhau");
            }
            return View(new DatLaiMatKhauVM());
        }

        [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
        public ActionResult DatLaiMatKhau(DatLaiMatKhauVM vm)
        {
            if (!SessionQuenMatKhauHopLe())
            {
                XoaSessionQuenMatKhau();
                TempData["Loi"] = "Phiên đặt lại mật khẩu đã hết hạn (quá 10 phút). Vui lòng xác minh lại.";
                return RedirectToAction("QuenMatKhau");
            }

            if (!ModelState.IsValid) return View(vm);

            int maNd = (int)Session["QMK_MaNguoiDung"];
            var kq = _taiKhoanService.DatLaiMatKhau(maNd, vm.MatKhauMoi);
            if (!kq.ThanhCong)
            {
                ModelState.AddModelError("", kq.Loi);
                return View(vm);
            }

            XoaSessionQuenMatKhau();
            TempData["ThanhCong"] = "Đặt lại mật khẩu thành công! Vui lòng đăng nhập bằng mật khẩu mới.";
            return RedirectToAction("DangNhap");
        }

        [PhanQuyen]
        public ActionResult DoiMatKhau()
        {
            return View(new DoiMatKhauVM());
        }

        [HttpPost, PhanQuyen, ValidateAntiForgeryToken]
        public ActionResult DoiMatKhau(DoiMatKhauVM vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var kq = _taiKhoanService.DoiMatKhau(CurrentUserId, vm);
            if (!kq.ThanhCong)
            {
                ModelState.AddModelError("", kq.Loi);
                return View(vm);
            }

            TempData["ThanhCong"] = "Đổi mật khẩu thành công.";
            return RedirectToAction("HoSo");
        }

        [PhanQuyen]
        public ActionResult HoSo()
        {
            var vm = _taiKhoanService.LayHoSo(CurrentUserId);
            if (vm == null) return HttpNotFound();
            return View(vm);
        }

        [HttpPost, PhanQuyen, ValidateAntiForgeryToken]
        public ActionResult HoSo(HoSoVM vm)
        {
            var hoSoHienTai = _taiKhoanService.LayHoSo(CurrentUserId);
            if (hoSoHienTai == null) return HttpNotFound();
            vm.Email = hoSoHienTai.Email;

            if (!ModelState.IsValid) return View(vm);

            var kq = _taiKhoanService.CapNhatHoSo(CurrentUserId, vm);
            if (!kq.ThanhCong)
            {
                ModelState.AddModelError("", kq.Loi);
                return View(vm);
            }

            Session["HoTen"] = vm.HoTen.Trim();
            TempData["ThanhCong"] = "Cập nhật thông tin hồ sơ thành công.";
            return RedirectToAction("HoSo");
        }

        [AllowAnonymous]
        public ActionResult KhongCoQuyen()
        {
            return View();
        }

        private bool SessionQuenMatKhauHopLe()
        {
            var ma = Session["QMK_MaNguoiDung"] as int?;
            var hetHan = Session["QMK_HetHan"] as DateTime?;
            return ma.HasValue && hetHan.HasValue && hetHan.Value > DateTime.Now;
        }

        private void XoaSessionQuenMatKhau()
        {
            Session.Remove("QMK_Email");
            Session.Remove("QMK_MaNguoiDung");
            Session.Remove("QMK_HetHan");
        }
    }
}
