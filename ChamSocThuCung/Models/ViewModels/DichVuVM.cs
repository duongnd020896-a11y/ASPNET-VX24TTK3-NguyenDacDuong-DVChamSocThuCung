using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web;

namespace ChamSocThuCung.Models.ViewModels
{
    public class DichVuVM : IValidatableObject
    {
        public int MaDichVu { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên dịch vụ.")]
        [StringLength(100, ErrorMessage = "Tên dịch vụ tối đa 100 ký tự.")]
        [Display(Name = "Tên dịch vụ")]
        public string TenDichVu { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn loại dịch vụ.")]
        [StringLength(50)]
        [Display(Name = "Loại dịch vụ")]
        public string LoaiDichVu { get; set; }

        [Display(Name = "Mô tả")]
        public string MoTa { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn loại thú cưng áp dụng.")]
        [StringLength(20)]
        [Display(Name = "Loại thú cưng áp dụng")]
        public string LoaiThuCungApDung { get; set; }

        [StringLength(300, ErrorMessage = "Lưu ý trước khi đặt tối đa 300 ký tự.")]
        [Display(Name = "Lưu ý trước khi đặt")]
        public string LuuYTruocKhiDat { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập giá dịch vụ.")]
        [Range(0, 100000000, ErrorMessage = "Giá dịch vụ phải lớn hơn hoặc bằng 0.")]
        [Display(Name = "Giá (VNĐ)")]
        public decimal Gia { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập thời lượng.")]
        [Range(1, 120, ErrorMessage = "Thời lượng dịch vụ phải từ 1 đến 120 phút (phù hợp 1 khung giờ 2 giờ).")]
        [Display(Name = "Thời lượng (phút)")]
        public int ThoiLuongPhut { get; set; }

        [StringLength(250)]
        [Display(Name = "Đường dẫn hình ảnh")]
        public string HinhAnh { get; set; }

        [Display(Name = "Tải ảnh mới")]
        public HttpPostedFileBase TepHinhAnh { get; set; }

        [Display(Name = "Đang hoạt động")]
        public bool HoatDong { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (LoaiThuCungApDung != "Chó" && LoaiThuCungApDung != "Mèo" && LoaiThuCungApDung != "Tất cả")
            {
                yield return new ValidationResult("Loại thú cưng áp dụng phải là Chó, Mèo hoặc Tất cả.", new[] { "LoaiThuCungApDung" });
            }
        }
    }
}
