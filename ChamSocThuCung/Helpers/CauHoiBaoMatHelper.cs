using System.Collections.Generic;
using System.Web.Mvc;

namespace ChamSocThuCung.Helpers
{
    public static class CauHoiBaoMatHelper
    {
        public const string CauHoiGiaCoDinh = "Tên thú cưng đầu tiên của bạn là gì?";

        public static readonly string[] DanhSachCauHoi =
        {
            "Tên thú cưng đầu tiên của bạn là gì?",
            "Tên trường tiểu học đầu tiên của bạn là gì?",
            "Thành phố nơi bạn sinh ra là ở đâu?",
            "Món ăn yêu thích nhất của bạn là gì?",
            "Tên người bạn thân thời thơ ấu của bạn là gì?"
        };

        public static List<SelectListItem> TaoSelectList(string selected = null)
        {
            var list = new List<SelectListItem>();
            foreach (var q in DanhSachCauHoi)
            {
                list.Add(new SelectListItem
                {
                    Text = q,
                    Value = q,
                    Selected = q == selected
                });
            }
            return list;
        }
    }
}
