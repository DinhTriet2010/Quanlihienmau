using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyHienMau.Models.Entities
{
    // 9. Lớp KetQuaXetNghiem (Kết quả xét nghiệm)
    public class KetQuaXetNghiem
    {
        [Key]
        public string maLanHien { get; set; } = null!;
        public string? maLichSu { get; set; }
        public string? maLanHienThayThe { get; set; }

        public bool? ketQuaHiv { get; set; }
        public bool? ketQuaHcv { get; set; }
        public bool? ketQuaHsv { get; set; }
        public bool? ketQuaSyphilis { get; set; }
        public bool? ketQuaMalaria { get; set; }

        [ForeignKey("maLichSu")]
        public virtual LichSuHienMau? LichSuHienMau { get; set; }
    }
}
