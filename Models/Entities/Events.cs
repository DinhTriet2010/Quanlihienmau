using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyHienMau.Models.Entities
{
    // 13. Lớp SuKienHienMau (Sự kiện hiến máu - tổ chức sự kiện hiến máu)
    public class SuKienHienMau
    {
        [Key]
        public string maSuKien { get; set; } = null!;
        public string? tenSuKien { get; set; }
        public string? benhVienToChuc { get; set; } // Bệnh viện/cơ sở tổ chức

        public DateTime? thoiGianBatDau { get; set; }
        public DateTime? thoiGianKetThuc { get; set; }
        public string? trangThai { get; set; } // Sắp diễn ra, Đang diễn ra, Đã kết thúc, Hủy
        public DateTime? ngayTao { get; set; }
        public DateTime? ngayCapNhat { get; set; }

        public virtual ICollection<KhungThoiGian>? KhungThoiGian { get; set; }
    }

    // 14. Lớp KhungThoiGian (Khung thời gian làm việc)
    public class KhungThoiGian
    {
        [Key]
        public string maKhungThoiGian { get; set; } = null!;
        public string? maSuKien { get; set; }

        public DateTime? thoiGianMo { get; set; }
        public DateTime? thoiGianDong { get; set; }
        public int? soNguoiToiDa { get; set; }
        public int? soNguoiDaDat { get; set; }

        [ForeignKey("maSuKien")]
        public virtual SuKienHienMau? SuKienHienMau { get; set; }
    }
}
