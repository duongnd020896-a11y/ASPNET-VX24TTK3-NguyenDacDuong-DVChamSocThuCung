using System.Collections.Generic;
using System.Linq;
using ChamSocThuCung.Helpers;
using ChamSocThuCung.Models;
using ChamSocThuCung.Models.ViewModels;

namespace ChamSocThuCung.Services
{
    public class ThongKeService
    {
        private readonly ChamSocThuCungDb _db;

        public ThongKeService(ChamSocThuCungDb db)
        {
            _db = db;
        }

        public List<ThongKeThangVM> ThongKeDoanhThuTheoNam(int nam)
        {
            var theoThang = _db.DonDatLich.AsNoTracking()
                .Where(d => d.TrangThai == TrangThaiDonHelper.HoanThanh && d.NgayHen.Year == nam)
                .GroupBy(d => d.NgayHen.Month)
                .Select(g => new
                {
                    Thang = g.Key,
                    SoDon = g.Count(),
                    DoanhThu = g.Sum(x => x.TongTien)
                })
                .ToList();

            return Enumerable.Range(1, 12).Select(t =>
            {
                var x = theoThang.FirstOrDefault(m => m.Thang == t);
                return new ThongKeThangVM
                {
                    Thang = t,
                    SoDon = x != null ? x.SoDon : 0,
                    DoanhThu = x != null ? x.DoanhThu : 0m
                };
            }).ToList();
        }
    }
}
