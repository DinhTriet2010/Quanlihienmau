using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyHienMau.Models.Entities
{
    [Table("PhieuSangLoc")]
    public class PhieuSangLoc
    {
        [Key]
        [StringLength(50)]
        public string maphieu { get; set; }

        [StringLength(50)]
        public string? malichhien { get; set; }

        [ForeignKey("malichhien")]
        public virtual LichHien? LichHien { get; set; }

        [Column(TypeName = "decimal(5, 2)")]
        public decimal? chisoBMI { get; set; }

        [Column(TypeName = "decimal(4, 1)")]
        public double? nhietdo { get; set; }

        [StringLength(20)]
        public string? huyetap { get; set; }

        public int? mach { get; set; }

        public bool? cau1 { get; set; }
        public bool? cau2 { get; set; }
        public bool? cau3 { get; set; }
        public bool? cau4 { get; set; }

        [Column("KL")]
        public int? ketluan { get; set; }

        [Column(TypeName = "nvarchar(max)")]
        public string? lydo { get; set; }
    }
}