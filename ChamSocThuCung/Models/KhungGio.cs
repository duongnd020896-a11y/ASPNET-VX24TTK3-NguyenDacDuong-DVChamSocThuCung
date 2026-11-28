using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChamSocThuCung.Models
{
    [Table("DM_KhungGio")]
    public partial class KhungGio
    {
        public KhungGio()
        {
            DonDatLich = new HashSet<DonDatLich>();
        }

        [Key]
        public int MaKhungGio { get; set; }

        [Required, StringLength(30)]
        public string TenKhungGio { get; set; }

        public TimeSpan GioBatDau { get; set; }

        public TimeSpan GioKetThuc { get; set; }

        public bool HoatDong { get; set; }

        public virtual ICollection<DonDatLich> DonDatLich { get; set; }
    }
}
