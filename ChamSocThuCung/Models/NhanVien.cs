using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChamSocThuCung.Models
{
    [Table("DM_NhanVien")]
    public partial class NhanVien
    {
        public NhanVien()
        {
            DonDatLich = new HashSet<DonDatLich>();
        }

        [Key]
        public int MaNhanVien { get; set; }

        [Required, StringLength(100)]
        public string HoTen { get; set; }

        [Required, StringLength(15)]
        public string SoDienThoai { get; set; }

        [Required, StringLength(100)]
        public string ChuyenMon { get; set; }

        public byte? NamKinhNghiem { get; set; }

        public bool HoatDong { get; set; }

        public virtual ICollection<DonDatLich> DonDatLich { get; set; }
    }
}
