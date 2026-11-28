using System.Collections.Generic;

namespace ChamSocThuCung.Models.ViewModels
{
    public class TrangChuVM
    {
        public TrangChuVM()
        {
            DichVuNoiBat = new List<DichVu>();
            NhanVienTieuBieu = new List<NhanVien>();
        }

        public List<DichVu> DichVuNoiBat { get; set; }
        public List<NhanVien> NhanVienTieuBieu { get; set; }
    }
}
