using QuanLyHienMau.Models.Entities;

namespace QuanLyHienMau.Models;

public class DoctorDashboardViewModel
{
    public Medical_Staff Doctor { get; set; }
    public List<EventViewModel> UpcomingEvents { get; set; } = new List<EventViewModel>();
    public string? Title { get; set; } = "Cổng Nhân viên Y tế";
    public string? Subtitle { get; set; } = "Vui lòng chọn một sự kiện để bắt đầu phiên làm việc";
}
