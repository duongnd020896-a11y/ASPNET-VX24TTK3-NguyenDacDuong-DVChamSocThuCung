using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChamSocThuCung.Models
{
    [Table("DM_DichVu")]
    public partial class DichVu
    {
        public DichVu()
        {
            ChiTietDonDatLich = new HashSet<ChiTietDonDatLich>();
        }

        [Key]
        public int MaDichVu { get; set; }

        [Required, StringLength(100)]
        public string TenDichVu { get; set; }

        [Required, StringLength(50)]
        public string LoaiDichVu { get; set; }

        public string MoTa { get; set; }

        [Required, StringLength(20)]
        public string LoaiThuCungApDung { get; set; }

        [StringLength(300)]
        public string LuuYTruocKhiDat { get; set; }

        public decimal Gia { get; set; }

        public int ThoiLuongPhut { get; set; }

        [StringLength(250)]
        public string HinhAnh { get; set; }

        public bool HoatDong { get; set; }

        public virtual ICollection<ChiTietDonDatLich> ChiTietDonDatLich { get; set; }
    }
}
