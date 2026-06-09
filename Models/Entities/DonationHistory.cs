using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyHienMau.Models.Entities
{
    // 10. Lớp LichHien (Lịch hiến máu)
    public class LichHien
    {
        [Key]
        public string maLichHien { get; set; } = null!;
        public string? maToKhai { get; set; }
        
        // 0: chờ xử lý, 1: có mặt chờ tiếp nhận, 2: đang khám sàng lọc, 3: thực hiện lấy máu, 4: tiến hành xét nghiệm, 5: kết thúc thành công, -1: hủy bỏ
        public int trangThai { get; set; } 

        [ForeignKey("maToKhai")]
        public virtual ToKhaiSucKhoe? ToKhaiSucKhoe { get; set; }
    }

    // 11. Lớp LichSuHienMau (Lịch sử hiến máu)
    public class LichSuHienMau
    {
        [Key]
        public string maLichSu { get; set; } = null!;
        public string? maNguoiHien { get; set; }

        public string? maSuKien { get; set; }
        public DateTime? ngayHien { get; set; }
        public int? luongMauHien { get; set; }
        public int? trangthai { get; set; }
        public string? ghichu { get; set; }
        

        [ForeignKey("maNguoiHien")]
        public virtual Donor? Donor { get; set; }

        [ForeignKey("maSuKien")]
        public virtual SuKienHienMau? SuKienHienMau { get; set; }

        // Mối quan hệ 1-1 với KetQuaXetNghiem
        public virtual ICollection<KetQuaXetNghiem>? KetQuaXetNghiem { get; set; }
    }

    // 12. Lớp DonViMau (Đơn vị máu được lưu trữ)
    [Table("donvimau")]
    public class DonViMau
    {
        [Key]
        [StringLength(20)]
        public string matui { get; set; } = null!;

        [Required]
        [StringLength(20)]
        public string maphieu { get; set; } = null!;

        public int thetich { get; set; }
        public DateTime thoiDiemLay { get; set; }
        public int? thoiLuong { get; set; }
        public int? trangthai { get; set; }
        public string? lydo { get; set; }

        [ForeignKey("maphieu")]
        public virtual PhieuSangLoc? PhieuSangLoc { get; set; }
    }
}
