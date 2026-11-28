using System;
using System.Security.Principal;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using System.Web.Security;
using ChamSocThuCung.Services;

namespace ChamSocThuCung
{
    public class MvcApplication : HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            TaiKhoanService.KhoiTaoDuLieuMau();
        }

        protected void Application_AuthenticateRequest(object sender, EventArgs e)
        {
            var cookie = Request.Cookies[FormsAuthentication.FormsCookieName];
            if (cookie == null || string.IsNullOrEmpty(cookie.Value)) return;

            FormsAuthenticationTicket ticket;
            try
            {
                ticket = FormsAuthentication.Decrypt(cookie.Value);
            }
            catch
            {
                return;
            }

            if (ticket == null || ticket.Expired) return;

            var roles = string.IsNullOrEmpty(ticket.UserData)
                ? new string[0]
                : new[] { ticket.UserData };

            HttpContext.Current.User = new GenericPrincipal(new GenericIdentity(ticket.Name), roles);
        }
    }
}
