using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChamSocThuCung.Models
{
    [Table("TK_ThuCung")]
    public partial class ThuCung
    {
        public ThuCung()
        {
            DonDatLich = new HashSet<DonDatLich>();
        }

        [Key]
        public int MaThuCung { get; set; }

        public int MaChuNuoi { get; set; }

        [Required, StringLength(50)]
        public string TenThuCung { get; set; }

        [Required, StringLength(30)]
        public string Loai { get; set; }

        [StringLength(50)]
        public string Giong { get; set; }

        [StringLength(10)]
        public string GioiTinh { get; set; }

        [Column(TypeName = "date")]
        public DateTime? NgaySinh { get; set; }

        [StringLength(50)]
        public string MauLong { get; set; }

        public decimal? CanNang { get; set; }

        [StringLength(300)]
        public string GhiChu { get; set; }

        public bool DaXoa { get; set; }

        [ForeignKey("MaChuNuoi")]
        public virtual NguoiDung NguoiDung { get; set; }

        public virtual ICollection<DonDatLich> DonDatLich { get; set; }

        [NotMapped]
        public string HienThiTuoi
        {
            get
            {
                if (!NgaySinh.HasValue) return "Chưa rõ";
                var today = DateTime.Today;
                var ns = NgaySinh.Value.Date;
                if (ns > today) return "Chưa rõ";

                int thang = (today.Year - ns.Year) * 12 + (today.Month - ns.Month);
                if (today.Day < ns.Day) thang--;
                if (thang < 1) return "Dưới 1 tháng";
                if (thang < 12) return thang + " tháng";
                int nam = thang / 12;
                int leThang = thang % 12;
                return leThang > 0 ? string.Format("{0} tuổi {1} tháng", nam, leThang) : (nam + " tuổi");
            }
        }
    }
}
