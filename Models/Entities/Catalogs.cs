using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyHienMau.Models.Entities
{
    // 5. Lớp DanhMucBenh (Danh mục bệnh)
    public class DanhMucBenh
    {
        [Key]
        public string maBenh { get; set; } = null!;
        public string? tenBenh { get; set; }
        public string? moTa { get; set; }
    }

    // 6. Lớp GiayChungNhan (Giấy chứng nhận)
    public class GiayChungNhan
    {
        [Key]
        public string maGiayChungNhan { get; set; } = null!;
        public string? maLoaiChungNhan { get; set; }
        public DateTime? ngayCapPhap { get; set; }
        public DateTime? ngayHetHan { get; set; }
    }
}
