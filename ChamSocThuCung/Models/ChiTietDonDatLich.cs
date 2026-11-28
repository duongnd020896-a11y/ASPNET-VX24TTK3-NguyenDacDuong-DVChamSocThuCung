using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChamSocThuCung.Models
{
    [Table("LH_ChiTietDonDatLich")]
    public partial class ChiTietDonDatLich
    {
        [Key]
        public int MaChiTiet { get; set; }

        public int MaDon { get; set; }

        public int MaDichVu { get; set; }

        public decimal DonGia { get; set; }

        public int ThoiLuongPhut { get; set; }

        [ForeignKey("MaDon")]
        public virtual DonDatLich DonDatLich { get; set; }

        [ForeignKey("MaDichVu")]
        public virtual DichVu DichVu { get; set; }
    }
}
