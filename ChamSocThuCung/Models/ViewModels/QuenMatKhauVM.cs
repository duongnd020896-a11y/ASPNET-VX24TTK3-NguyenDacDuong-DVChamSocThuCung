using System.ComponentModel.DataAnnotations;

namespace ChamSocThuCung.Models.ViewModels
{
    public class QuenMatKhauVM
    {
        [Required(ErrorMessage = "Vui lòng nhập email đã đăng ký.")]
        [EmailAddress(ErrorMessage = "Email không đúng định dạng.")]
        [Display(Name = "Email")]
        public string Email { get; set; }
    }
}
