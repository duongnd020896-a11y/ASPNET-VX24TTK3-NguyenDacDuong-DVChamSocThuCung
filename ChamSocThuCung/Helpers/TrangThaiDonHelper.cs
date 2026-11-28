namespace ChamSocThuCung.Helpers
{
    public static class TrangThaiDonHelper
    {
        public const byte DaDat = 0;
        public const byte DangThucHien = 1;
        public const byte HoanThanh = 2;
        public const byte DaHuy = 3;

        public static string Ten(byte trangThai)
        {
            switch (trangThai)
            {
                case DaDat: return "Đã đặt";
                case DangThucHien: return "Đang thực hiện";
                case HoanThanh: return "Hoàn thành";
                case DaHuy: return "Đã hủy";
                default: return "Không xác định";
            }
        }

        public static string BadgeClass(byte trangThai)
        {
            switch (trangThai)
            {
                case DaDat: return "badge bg-info text-dark";
                case DangThucHien: return "badge bg-warning text-dark";
                case HoanThanh: return "badge bg-success";
                case DaHuy: return "badge bg-danger";
                default: return "badge bg-secondary";
            }
        }
    }
}
