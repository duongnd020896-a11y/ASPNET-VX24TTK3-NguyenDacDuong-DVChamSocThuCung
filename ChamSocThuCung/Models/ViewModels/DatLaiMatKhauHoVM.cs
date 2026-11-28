using System.ComponentModel.DataAnnotations;

namespace ChamSocThuCung.Models.ViewModels
{
    public class DatLaiMatKhauHoVM
    {
        public int MaNguoiDung { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu tạm.")]
        [MinLength(8, ErrorMessage = "Mật khẩu phải có ít nhất 8 ký tự.")]
        [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d).{8,}$", ErrorMessage = "Mật khẩu phải từ 8 ký tự trở lên, bao gồm cả chữ và số.")]
        public string MatKhauTam { get; set; }
    }
}
