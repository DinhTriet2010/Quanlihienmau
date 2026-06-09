using Microsoft.EntityFrameworkCore;
using QuanLyHienMau.Models;
using QuanLyHienMau.Models.Entities;

namespace QuanLyHienMau.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // User related
        public DbSet<User> User { get; set; }
        public DbSet<Donor> Donor { get; set; }
        public DbSet<Medical_Staff> Medical_Staff { get; set; }
        public DbSet<Manager> Manager { get; set; }

        // Catalogs
        public DbSet<DanhMucBenh> DanhMucBenh { get; set; }
        public DbSet<GiayChungNhan> GiayChungNhan { get; set; }

        // Health Declarations
        public DbSet<ToKhaiSucKhoe> ToKhaiSucKhoe { get; set; }
        public DbSet<PhieuSangLoc> PhieuSangLoc { get; set; }

        // Test Results
        public DbSet<KetQuaXetNghiem> KetQuaXetNghiem { get; set; }

        // Donation History
        public DbSet<LichHien> LichHien { get; set; }
        public DbSet<LichSuHienMau> LichSuHienMau { get; set; }
        public DbSet<DonViMau> DonViMau { get; set; }

        // Events
        public DbSet<SuKienHienMau> SuKienHienMau { get; set; }
        public DbSet<KhungThoiGian> KhungThoiGian { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure SuKienHienMau - Ignore columns that don't exist in database
            modelBuilder.Entity<SuKienHienMau>()
                .Ignore(e => e.ngayCapNhat);
            
            modelBuilder.Entity<SuKienHienMau>()
                .Ignore(e => e.ngayTao);

            // Configure cascade delete for KhungThoiGian -> SuKienHienMau
            modelBuilder.Entity<KhungThoiGian>()
                .HasOne(k => k.SuKienHienMau)
                .WithMany(s => s.KhungThoiGian)
                .HasForeignKey(k => k.maSuKien)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure relationship for PhieuSangLoc -> LichHien
            modelBuilder.Entity<PhieuSangLoc>()
                .HasOne(p => p.LichHien)
                .WithOne()
                .HasForeignKey<PhieuSangLoc>(p => p.malichhien);
        }
    }
}