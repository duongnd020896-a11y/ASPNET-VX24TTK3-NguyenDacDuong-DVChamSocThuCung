using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ChamSocThuCung.Models.ViewModels
{
    public class DatLichVM : IValidatableObject
    {
        public DatLichVM()
        {
            MaDichVus = new List<int>();
            DanhSachThuCung = new List<ThuCung>();
            DanhSachDichVu = new List<DichVu>();
        }

        [Required(ErrorMessage = "Vui lòng chọn thú cưng.")]
        [Display(Name = "Thú cưng")]
        public int? MaThuCung { get; set; }

        [Display(Name = "Dịch vụ")]
        public List<int> MaDichVus { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn ngày hẹn.")]
        [DataType(DataType.Date)]
        [Display(Name = "Ngày hẹn")]
        public DateTime NgayHen { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn khung giờ.")]
        [Display(Name = "Khung giờ")]
        public int? MaKhungGio { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập địa chỉ thực hiện.")]
        [StringLength(250, ErrorMessage = "Địa chỉ thực hiện tối đa 250 ký tự.")]
        [Display(Name = "Địa chỉ thực hiện")]
        public string DiaChi { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại liên hệ tại nhà.")]
        [RegularExpression(@"^0\d{9}$", ErrorMessage = "Số điện thoại liên hệ phải gồm 10 chữ số và bắt đầu bằng số 0.")]
        [Display(Name = "Số điện thoại liên hệ tại nhà")]
        public string SoDienThoaiLienHe { get; set; }

        [StringLength(300, ErrorMessage = "Ghi chú tối đa 300 ký tự.")]
        [Display(Name = "Ghi chú")]
        public string GhiChu { get; set; }

        // Dữ liệu hiển thị cho form
        public List<ThuCung> DanhSachThuCung { get; set; }
        public List<DichVu> DanhSachDichVu { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (MaDichVus == null || MaDichVus.Count == 0)
            {
                yield return new ValidationResult("Vui lòng chọn ít nhất 1 dịch vụ.", new[] { "MaDichVus" });
            }

            if (NgayHen.Date < DateTime.Today || NgayHen.Date > DateTime.Today.AddDays(14))
            {
                yield return new ValidationResult("Ngày hẹn phải từ hôm nay đến tối đa 14 ngày sau.", new[] { "NgayHen" });
            }
        }
    }
}
