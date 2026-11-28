using System.ComponentModel.DataAnnotations;

namespace ChamSocThuCung.Models.ViewModels
{
    public class NhanVienVM
    {
        public int MaNhanVien { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập họ tên nhân viên.")]
        [StringLength(100, ErrorMessage = "Họ tên tối đa 100 ký tự.")]
        [Display(Name = "Họ tên")]
        public string HoTen { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
        [RegularExpression(@"^0\d{9}$", ErrorMessage = "Số điện thoại phải gồm 10 chữ số và bắt đầu bằng số 0.")]
        [Display(Name = "Số điện thoại")]
        public string SoDienThoai { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập chuyên môn.")]
        [StringLength(100, ErrorMessage = "Chuyên môn tối đa 100 ký tự.")]
        [Display(Name = "Chuyên môn")]
        public string ChuyenMon { get; set; }

        [Range(0, 60, ErrorMessage = "Số năm kinh nghiệm phải từ 0 đến 60.")]
        [Display(Name = "Số năm kinh nghiệm")]
        public byte? NamKinhNghiem { get; set; }

        [Display(Name = "Đang hoạt động")]
        public bool HoatDong { get; set; }
    }
}
