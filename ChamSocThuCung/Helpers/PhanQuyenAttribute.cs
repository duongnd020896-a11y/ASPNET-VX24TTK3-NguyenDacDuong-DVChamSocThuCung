using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using ChamSocThuCung.Models;

namespace ChamSocThuCung.Helpers
{
    public class PhanQuyenAttribute : AuthorizeAttribute
    {
        public PhanQuyenAttribute(params string[] vaiTro)
        {
            if (vaiTro != null && vaiTro.Length > 0)
            {
                Roles = string.Join(",", vaiTro);
            }
        }

        protected override bool AuthorizeCore(HttpContextBase httpContext)
        {
            if (!base.AuthorizeCore(httpContext)) return false;

            int maNd;
            if (!int.TryParse(httpContext.User.Identity.Name, out maNd)) return false;

            using (var db = new ChamSocThuCungDb())
            {
                var nd = db.NguoiDung.AsNoTracking()
                    .Where(x => x.MaNguoiDung == maNd)
                    .Select(x => new { x.HoatDong, x.VaiTro })
                    .FirstOrDefault();

                if (nd == null || !nd.HoatDong)
                {
                    FormsAuthentication.SignOut();
                    if (httpContext.Session != null)
                    {
                        httpContext.Session.Clear();
                        httpContext.Session.Abandon();
                    }
                    httpContext.Items["TaiKhoanBiKhoa"] = true;
                    return false;
                }

                if (!string.IsNullOrEmpty(Roles))
                {
                    var allowedRoles = Roles.Split(',').Select(r => r.Trim());
                    return allowedRoles.Contains(nd.VaiTro, StringComparer.OrdinalIgnoreCase);
                }

                return true;
            }
        }

        protected override void HandleUnauthorizedRequest(AuthorizationContext ctx)
        {
            bool biKhoa = ctx.HttpContext.Items["TaiKhoanBiKhoa"] as bool? ?? false;
            if (!biKhoa && ctx.HttpContext.User.Identity.IsAuthenticated)
            {
                ctx.Result = new RedirectResult("~/TaiKhoan/KhongCoQuyen");
                return;
            }

            if (ctx.HttpContext.Request.IsAjaxRequest())
            {
                ctx.Result = new JsonResult
                {
                    Data = new { thanhCong = false, loi = "Phiên đăng nhập đã hết hạn, vui lòng đăng nhập lại." },
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet
                };
                ctx.HttpContext.Response.StatusCode = 401;
                return;
            }

            ctx.Result = new RedirectResult("~/TaiKhoan/DangNhap?returnUrl="
                + HttpUtility.UrlEncode(ctx.HttpContext.Request.RawUrl));
        }
    }
}
