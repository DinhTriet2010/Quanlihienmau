using QuanLyHienMau.Models.Entities;

namespace QuanLyHienMau.Models
{
    /// <summary>
    /// ViewModel cho Donor Dashboard
    /// </summary>
    public class DonorDashboardViewModel
    {
        public Donor? Donor { get; set; }
        public int SoLanHienMau { get; set; }
        public int TongLuongMau { get; set; }
        public string NhomMau { get; set; } = "Chưa cập nhật";
        public List<LichSuHienMau> LichSuHienMau { get; set; } = new();
        public List<SuKienHienMau> SuKienHienMau { get; set; } = new();
    }
}
