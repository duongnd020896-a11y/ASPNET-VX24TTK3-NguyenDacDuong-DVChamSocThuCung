using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace ChamSocThuCung.Helpers
{
    public static class ChuoiHelper
    {
        // Chuẩn hóa câu trả lời bảo mật: bỏ dấu, chữ thường, đ -> d, gom khoảng trắng
        public static string ChuanHoa(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return "";
            var d = s.Trim().ToLowerInvariant().Replace('đ', 'd').Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();
            foreach (var c in d)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(c);
                }
            }
            return Regex.Replace(sb.ToString(), @"\s+", " ");
        }

        public static string DinhDangTien(decimal tien)
        {
            return string.Format(CultureInfo.GetCultureInfo("vi-VN"), "{0:N0} đ", tien);
        }
    }
}
