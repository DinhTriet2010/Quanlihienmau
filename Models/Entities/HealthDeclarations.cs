using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyHienMau.Models.Entities
{
    // 7. Lớp ToKhaiSucKhoe (Tờ khai sức khỏe)
    public class ToKhaiSucKhoe
    {
        [Key]
        public string maToKhai { get; set; } = null!;
        public string? maNguoiHien { get; set; }
        public string? maKhungThoiGian { get; set; } // Khung thời gian được chọn

        public DateTime? ngayKhai { get; set; }

        // 5 Câu hỏi sức khỏe (bool)
        public bool? cau1 { get; set; } // Hôm nay bạn có khỏe không?
        public bool? cau2 { get; set; } // Hôm qua bạn có uống rượu, bia không?
        public bool? cau3 { get; set; } // Bạn có bị sốt, ho, đau họng không?
        public bool? cau4 { get; set; } // Bạn có bị đau đầu, chóng mặt không?
        public bool? cau5 { get; set; } // Bạn có đang uống thuốc không?

        [ForeignKey("maNguoiHien")]
        public virtual Donor? Donor { get; set; }

        [ForeignKey("maKhungThoiGian")]
        public virtual KhungThoiGian? KhungThoiGian { get; set; }

        public virtual LichHien? LichHien { get; set; }
    }
}
