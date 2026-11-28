using System.ComponentModel.DataAnnotations;

namespace ChamSocThuCung.Models.ViewModels
{
    public class XacMinhVM
    {
        public string Email { get; set; }
        public string CauHoiBaoMat { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập câu trả lời bảo mật.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Câu trả lời bảo mật phải từ 2 đến 50 ký tự.")]
        [Display(Name = "Câu trả lời")]
        public string CauTraLoi { get; set; }
    }
}
