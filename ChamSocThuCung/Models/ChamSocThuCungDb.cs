using System.Data.Entity;

namespace ChamSocThuCung.Models
{
    public partial class ChamSocThuCungDb : DbContext
    {
        static ChamSocThuCungDb()
        {
            Database.SetInitializer<ChamSocThuCungDb>(null);
        }

        public ChamSocThuCungDb()
            : base("name=ChamSocThuCungDb")
        {
        }

        public virtual DbSet<NguoiDung> NguoiDung { get; set; }
        public virtual DbSet<ThuCung> ThuCung { get; set; }
        public virtual DbSet<DichVu> DichVu { get; set; }
        public virtual DbSet<NhanVien> NhanVien { get; set; }
        public virtual DbSet<KhungGio> KhungGio { get; set; }
        public virtual DbSet<DonDatLich> DonDatLich { get; set; }
        public virtual DbSet<ChiTietDonDatLich> ChiTietDonDatLich { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<NguoiDung>()
                .Property(e => e.SoDienThoai)
                .IsUnicode(false);

            modelBuilder.Entity<NguoiDung>()
                .HasMany(e => e.ThuCung)
                .WithRequired(e => e.NguoiDung)
                .HasForeignKey(e => e.MaChuNuoi)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<NguoiDung>()
                .HasMany(e => e.DonDatLich)
                .WithRequired(e => e.NguoiDung)
                .HasForeignKey(e => e.MaKhachHang)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ThuCung>()
                .Property(e => e.CanNang)
                .HasPrecision(5, 2);

            modelBuilder.Entity<ThuCung>()
                .HasMany(e => e.DonDatLich)
                .WithRequired(e => e.ThuCung)
                .HasForeignKey(e => e.MaThuCung)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<DichVu>()
                .Property(e => e.Gia)
                .HasPrecision(12, 0);

            modelBuilder.Entity<DichVu>()
                .HasMany(e => e.ChiTietDonDatLich)
                .WithRequired(e => e.DichVu)
                .HasForeignKey(e => e.MaDichVu)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<NhanVien>()
                .Property(e => e.SoDienThoai)
                .IsUnicode(false);

            modelBuilder.Entity<NhanVien>()
                .HasMany(e => e.DonDatLich)
                .WithRequired(e => e.NhanVien)
                .HasForeignKey(e => e.MaNhanVien)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<KhungGio>()
                .HasMany(e => e.DonDatLich)
                .WithRequired(e => e.KhungGio)
                .HasForeignKey(e => e.MaKhungGio)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<DonDatLich>()
                .Property(e => e.SoDienThoaiLienHe)
                .IsUnicode(false);

            modelBuilder.Entity<DonDatLich>()
                .Property(e => e.TongTien)
                .HasPrecision(12, 0);

            modelBuilder.Entity<DonDatLich>()
                .HasMany(e => e.ChiTietDonDatLich)
                .WithRequired(e => e.DonDatLich)
                .HasForeignKey(e => e.MaDon)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ChiTietDonDatLich>()
                .Property(e => e.DonGia)
                .HasPrecision(12, 0);
        }
    }
}
