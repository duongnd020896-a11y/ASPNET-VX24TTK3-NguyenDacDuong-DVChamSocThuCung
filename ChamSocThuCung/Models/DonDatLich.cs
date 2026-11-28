using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChamSocThuCung.Models
{
    [Table("LH_DonDatLich")]
    public partial class DonDatLich
    {
        public DonDatLich()
        {
            ChiTietDonDatLich = new HashSet<ChiTietDonDatLich>();
        }

        [Key]
        public int MaDon { get; set; }

        public int MaKhachHang { get; set; }

        public int MaThuCung { get; set; }

        public int MaNhanVien { get; set; }

        public int MaKhungGio { get; set; }

        [Column(TypeName = "date")]
        public DateTime NgayHen { get; set; }

        [Required, StringLength(250)]
        public string DiaChiThucHien { get; set; }

        [Required, StringLength(15)]
        public string SoDienThoaiLienHe { get; set; }

        [StringLength(300)]
        public string GhiChu { get; set; }

        public decimal TongTien { get; set; }

        public byte TrangThai { get; set; }

        [StringLength(250)]
        public string LyDoHuy { get; set; }

        public DateTime NgayTao { get; set; }

        [ForeignKey("MaKhachHang")]
        public virtual NguoiDung NguoiDung { get; set; }

        [ForeignKey("MaThuCung")]
        public virtual ThuCung ThuCung { get; set; }

        [ForeignKey("MaNhanVien")]
        public virtual NhanVien NhanVien { get; set; }

        [ForeignKey("MaKhungGio")]
        public virtual KhungGio KhungGio { get; set; }

        public virtual ICollection<ChiTietDonDatLich> ChiTietDonDatLich { get; set; }
    }
}
