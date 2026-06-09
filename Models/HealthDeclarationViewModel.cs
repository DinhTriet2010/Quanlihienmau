using QuanLyHienMau.Models.Entities;

namespace QuanLyHienMau.Models
{
    public class HealthDeclarationViewModel
    {
        // Thông tin chung
        public string MaNguoiHien { get; set; } = string.Empty;
        public string HoTen { get; set; } = string.Empty;
        public DateTime NgaySinh { get; set; }
        public string CCCD { get; set; } = string.Empty;
        public string DiaChi { get; set; } = string.Empty;
        
        // Thông tin sự kiện
        public string MaSuKien { get; set; } = string.Empty;
        public string TenSuKien { get; set; } = string.Empty;
        public DateTime ThoiGianBatDau { get; set; }
        public DateTime ThoiGianKetThuc { get; set; }
        
        // Khung thời gian
        public string MaKhungThoiGian { get; set; } = string.Empty;
        public List<KhungThoiGianDisplay> DanhSachKhungThoiGian { get; set; } = new();
        
        // Chỉ số cơ thể
        public int ChieuCao { get; set; }
        public double CanNang { get; set; }
        
        // 5 Câu hỏi sức khỏe (Có/Không)
        public bool CoKhoeHom { get; set; } // Cau1
        public bool CoUongRuouBia { get; set; } // Cau2
        public bool CoSotHoCuaTho { get; set; } // Cau3
        public bool CoDauDauChoMat { get; set; } // Cau4
        public bool CoDangUongThuoc { get; set; } // Cau5
        public string TrangThai { get; set; } = "Chưa nộp";
        
        // Kiểm tra lịch hẹn hiện tại (ToKhaiSucKhoe)
        public bool HasActiveAppointment { get; set; } = false;
        public string ActiveAppointmentTime { get; set; } = string.Empty;
    }

    // Class để hiển thị khung thời gian trong dropdown
    public class KhungThoiGianDisplay
    {
        public string MaKhungThoiGian { get; set; } = string.Empty;
        public string GioMoGioDong { get; set; } = string.Empty; // "07:00 - 09:00"
        public int SoNguoiToiDa { get; set; }
        public int SoNguoiDaDat { get; set; }
        public bool CoSan { get; set; } // true: còn chỗ, false: hết chỗ
    }
}
