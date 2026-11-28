namespace ChamSocThuCung.Helpers
{
    public class KetQua
    {
        public bool ThanhCong { get; set; }
        public string Loi { get; set; }
        public int MaDon { get; set; }

        public static KetQua Ok(int maDon = 0)
        {
            return new KetQua { ThanhCong = true, MaDon = maDon };
        }

        public static KetQua That(string loi)
        {
            return new KetQua { ThanhCong = false, Loi = loi };
        }
    }
}
