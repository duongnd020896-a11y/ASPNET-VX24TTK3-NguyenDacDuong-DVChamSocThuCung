using System.Linq;
using System.Web.Mvc;
using ChamSocThuCung.Models;

namespace ChamSocThuCung.Controllers
{
    public abstract class BaseController : Controller
    {
        protected readonly ChamSocThuCungDb db = new ChamSocThuCungDb();

        protected int CurrentUserId
        {
            get
            {
                if (User == null || !User.Identity.IsAuthenticated) return 0;
                int id;
                return int.TryParse(User.Identity.Name, out id) ? id : 0;
            }
        }

        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (User != null && User.Identity.IsAuthenticated && Session != null && Session["HoTen"] == null)
            {
                int maNd = CurrentUserId;
                if (maNd > 0)
                {
                    var hoTen = db.NguoiDung.AsNoTracking()
                        .Where(x => x.MaNguoiDung == maNd)
                        .Select(x => x.HoTen)
                        .FirstOrDefault();
                    if (!string.IsNullOrEmpty(hoTen))
                    {
                        Session["HoTen"] = hoTen;
                    }
                }
            }
            base.OnActionExecuting(filterContext);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
