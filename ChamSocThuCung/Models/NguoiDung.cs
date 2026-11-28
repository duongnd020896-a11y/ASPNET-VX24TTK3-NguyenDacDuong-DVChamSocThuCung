using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChamSocThuCung.Models
{
    [Table("TK_NguoiDung")]
    public partial class NguoiDung
    {
        public NguoiDung()
        {
            ThuCung = new HashSet<ThuCung>();
            DonDatLich = new HashSet<DonDatLich>();
        }

        [Key]
        public int MaNguoiDung { get; set; }

        [Required, StringLength(100)]
        public string HoTen { get; set; }

        [Required, StringLength(100)]
        public string Email { get; set; }

        [Required, StringLength(15)]
        public string SoDienThoai { get; set; }

        [Required, StringLength(200)]
        public string MatKhauHash { get; set; }

        [Required, StringLength(20)]
        public string VaiTro { get; set; }

        [StringLength(250)]
        public string DiaChi { get; set; }

        [Required, StringLength(200)]
        public string CauHoiBaoMat { get; set; }

        [Required, StringLength(200)]
        public string CauTraLoiHash { get; set; }

        public bool HoatDong { get; set; }

        public DateTime NgayTao { get; set; }

        public virtual ICollection<ThuCung> ThuCung { get; set; }
        public virtual ICollection<DonDatLich> DonDatLich { get; set; }
    }
}
