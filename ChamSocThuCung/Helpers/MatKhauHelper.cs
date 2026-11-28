namespace ChamSocThuCung.Helpers
{
    public static class MatKhauHelper
    {
        public static string Bam(string s)
        {
            return BCrypt.Net.BCrypt.HashPassword(s);
        }

        public static bool KiemTra(string s, string hash)
        {
            if (string.IsNullOrEmpty(s) || string.IsNullOrEmpty(hash)) return false;
            return BCrypt.Net.BCrypt.Verify(s, hash);
        }
    }
}
