using System.Web.Mvc;

namespace ChamSocThuCung.Areas.Admin
{
    public class AdminAreaRegistration : AreaRegistration
    {
        public override string AreaName => "Admin";

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
                name: "Admin_default",
                url: "Admin/{controller}/{action}/{id}",
                defaults: new { controller = "Don", action = "Index", id = UrlParameter.Optional },
                namespaces: new[] { "ChamSocThuCung.Areas.Admin.Controllers" }
            );
        }
    }
}
