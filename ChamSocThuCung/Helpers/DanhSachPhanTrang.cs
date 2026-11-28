using System;
using System.Collections.Generic;

namespace ChamSocThuCung.Helpers
{
    public class DanhSachPhanTrang<T>
    {
        public const int KichThuocMacDinh = 10;

        public IList<T> Items { get; private set; }
        public int TrangHienTai { get; private set; }
        public int KichThuocTrang { get; private set; }
        public int TongBanGhi { get; private set; }
        public int TongTrang { get; private set; }

        public bool CoTrangTruoc => TrangHienTai > 1;
        public bool CoTrangSau => TrangHienTai < TongTrang;

        public DanhSachPhanTrang(IList<T> items, int tongBanGhi, int trangHienTai, int kichThuocTrang = KichThuocMacDinh)
        {
            Items = items ?? new List<T>();
            TongBanGhi = tongBanGhi;
            KichThuocTrang = kichThuocTrang > 0 ? kichThuocTrang : KichThuocMacDinh;
            TongTrang = tongBanGhi == 0 ? 1 : (int)Math.Ceiling(tongBanGhi / (double)KichThuocTrang);
            TrangHienTai = trangHienTai < 1 ? 1 : (trangHienTai > TongTrang ? TongTrang : trangHienTai);
        }
    }
}
