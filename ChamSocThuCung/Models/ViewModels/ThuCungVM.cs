using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ChamSocThuCung.Models.ViewModels
{
    public class ThuCungVM : IValidatableObject
    {
        public int MaThuCung { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên thú cưng.")]
        [StringLength(50, ErrorMessage = "Tên thú cưng tối đa 50 ký tự.")]
        [Display(Name = "Tên thú cưng")]
        public string TenThuCung { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn loài thú cưng.")]
        [StringLength(30)]
        [Display(Name = "Loài")]
        public string Loai { get; set; }

        [StringLength(50, ErrorMessage = "Giống tối đa 50 ký tự.")]
        [Display(Name = "Giống")]
        public string Giong { get; set; }

        [StringLength(10)]
        [Display(Name = "Giới tính")]
        public string GioiTinh { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Ngày sinh")]
        public DateTime? NgaySinh { get; set; }

        [StringLength(50, ErrorMessage = "Màu lông tối đa 50 ký tự.")]
        [Display(Name = "Màu lông")]
        public string MauLong { get; set; }

        [Range(0.1, 200, ErrorMessage = "Cân nặng phải từ 0.1 đến 200 kg.")]
        [Display(Name = "Cân nặng (kg)")]
        public decimal? CanNang { get; set; }

        [StringLength(300, ErrorMessage = "Ghi chú tối đa 300 ký tự.")]
        [Display(Name = "Ghi chú (dị ứng, lưu ý chăm sóc)")]
        public string GhiChu { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (NgaySinh.HasValue && NgaySinh.Value.Date > DateTime.Today)
            {
                yield return new ValidationResult("Ngày sinh thú cưng không được ở tương lai.", new[] { "NgaySinh" });
            }

            if (Loai != "Chó" && Loai != "Mèo" && Loai != "Khác")
            {
                yield return new ValidationResult("Loài thú cưng chỉ chấp nhận Chó, Mèo hoặc Khác.", new[] { "Loai" });
            }

            if (!string.IsNullOrEmpty(GioiTinh) && GioiTinh != "Đực" && GioiTinh != "Cái")
            {
                yield return new ValidationResult("Giới tính chỉ chấp nhận Đực hoặc Cái.", new[] { "GioiTinh" });
            }
        }
    }
}
