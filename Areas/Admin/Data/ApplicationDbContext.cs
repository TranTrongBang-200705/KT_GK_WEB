using Microsoft.EntityFrameworkCore;
using KT_GK_WEB.Models;

namespace KT_GK_WEB.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
        public DbSet<NganhHoc> NganhHocs { get; set; }
        public DbSet<SinhVien> SinhViens { get; set; }
        public DbSet<HocPhan> HocPhans { get; set; }
        public DbSet<DangKy> DangKys { get; set; }
        public DbSet<ChiTietDangKy> ChiTietDangKys { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Cấu hình khóa chính cho ChiTietDangKy
            modelBuilder.Entity<ChiTietDangKy>()
                .HasKey(ct => new { ct.MaDK, ct.MaHP });

            // Cấu hình quan hệ
            modelBuilder.Entity<ChiTietDangKy>()
                .HasOne(ct => ct.DangKy)
                .WithMany(dk => dk.ChiTietDangKys)
                .HasForeignKey(ct => ct.MaDK);

            modelBuilder.Entity<ChiTietDangKy>()
                .HasOne(ct => ct.HocPhan)
                .WithMany(hp => hp.ChiTietDangKys)
                .HasForeignKey(ct => ct.MaHP);

            modelBuilder.Entity<DangKy>()
                .HasOne(dk => dk.SinhVien)
                .WithMany(sv => sv.DangKys)
                .HasForeignKey(dk => dk.MaSV);

            modelBuilder.Entity<SinhVien>()
                .HasOne(sv => sv.NganhHoc)
                .WithMany(nh => nh.SinhViens)
                .HasForeignKey(sv => sv.MaNganh);

            // Seed dữ liệu từ SQL mẫu
            modelBuilder.Entity<NganhHoc>().HasData(
                new NganhHoc { MaNganh = "CNTT", TenNganh = "Công nghệ thông tin" },
                new NganhHoc { MaNganh = "QTKD", TenNganh = "Quản trị kinh doanh" }
            );

            modelBuilder.Entity<SinhVien>().HasData(
                new SinhVien
                {
                    MaSV = "0123456789",
                    HoTen = "Nguyễn Văn A",
                    GioiTinh = "Nam",
                    NgaySinh = new DateTime(2000, 2, 12),
                    Hinh = "/Content/images/sv1.jpg",
                    MaNganh = "CNTT"
                },
                new SinhVien
                {
                    MaSV = "9876543210",
                    HoTen = "Nguyễn Thị B",
                    GioiTinh = "Nữ",
                    NgaySinh = new DateTime(2000, 7, 3),
                    Hinh = "/Content/images/sv2.jpg",
                    MaNganh = "QTKD"
                }
            );

            // Trong ApplicationDbContext.cs
            modelBuilder.Entity<HocPhan>().HasData(
                new HocPhan { MaHP = "CNTT01", TenHP = "Lập trình C", SoTinChi = 3, SoLuongDuKien = 99 },
                new HocPhan { MaHP = "CNTT02", TenHP = "Cơ sở dữ liệu", SoTinChi = 2, SoLuongDuKien = 99 },
                new HocPhan { MaHP = "QTKD01", TenHP = "Kinh tế vi mô", SoTinChi = 2, SoLuongDuKien = 99 },
                new HocPhan { MaHP = "QTKD02", TenHP = "Xác suất thống kê 1", SoTinChi = 3, SoLuongDuKien = 99 }
            );
        }
    }
}