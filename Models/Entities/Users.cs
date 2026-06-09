using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyHienMau.Models.Entities
{
    // 1. Lớp User (Lớp gốc)
    public class User
    {
        [Key]
        public string maNguoiDung { get; set; } = null!; // Dùng làm khóa chính chung
        public string? hoTen { get; set; }
        public string? cccd { get; set; } // Thêm trường CCCD ở đây
        public string? soDienThoai { get; set; }
        public string tenDangNhap { get; set; } = null!;
        public string matKhau { get; set; } = null!;
        public string? diaChi { get; set; }
        public DateTime ngaySinh { get; set; }
        public bool gioiTinh { get; set; } // True: Nam, False: Nữ
        public int vaiTro { get; set; } // 1: Admin, 2: Nhân viên, 3: Người hiến
    }

    // 2. Lớp Donor (Người hiến máu)
    public class Donor
    {
        [Key]
        public string maNguoiHien { get; set; } = null!; // Trùng với maNguoiDung

        public int? chieuCao { get; set; }
        [Column("canNang")]
        public double? CanNang { get; set; }
        public string? nhomMau { get; set; }

        // Mối quan hệ 1-1: maNguoiHien vừa là Khóa chính, vừa là Khóa ngoại
        [ForeignKey("maNguoiHien")]
        public virtual User User { get; set; } = null!;

        // Navigation properties
        public virtual ICollection<ToKhaiSucKhoe>? ToKhaiSucKhoe { get; set; }
        public virtual ICollection<LichSuHienMau>? LichSuHienMau { get; set; }
    }

    // 3. Lớp Medical_Staff (Nhân viên y tế)
    public class Medical_Staff
    {
        [Key]
        public string maNhanVien { get; set; } = null!; // Trùng với maNguoiDung

        public string? chuyenKhoa { get; set; }

        [ForeignKey("maNhanVien")]
        public virtual User User { get; set; } = null!;
    }

    // 4. Lớp Manager (Quản trị viên)
    public class Manager
    {
        [Key]
        public string maQuanTri { get; set; } = null!; // Trùng với maNguoiDung

        [ForeignKey("maQuanTri")]
        public virtual User User { get; set; } = null!;
    }
}
