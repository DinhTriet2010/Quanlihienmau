using Microsoft.EntityFrameworkCore;
using QuanLyHienMau.Data;
using QuanLyHienMau.Models.Entities;

namespace QuanLyHienMau.Services
{
    /// <summary>
    /// Service tự động cập nhật trạng thái sự kiện hiến máu dựa trên thời gian
    /// </summary>
    public class EventStatusUpdaterService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<EventStatusUpdaterService> _logger;
        private TimeSpan _updateInterval = TimeSpan.FromMinutes(1); // Cập nhật mỗi phút

        public EventStatusUpdaterService(IServiceProvider serviceProvider, ILogger<EventStatusUpdaterService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("EventStatusUpdaterService đã khởi động");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await UpdateEventStatusesAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Lỗi khi cập nhật trạng thái sự kiện");
                }

                // Đợi trước khi kiểm tra lần tiếp theo
                await Task.Delay(_updateInterval, stoppingToken);
            }

            _logger.LogInformation("EventStatusUpdaterService đã dừng");
        }

        private async Task UpdateEventStatusesAsync()
        {
            using (var scope = _serviceProvider.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var now = DateTime.Now;

                // Lấy tất cả sự kiện
                var events = await dbContext.SuKienHienMau.ToListAsync();

                bool hasChanges = false;

                foreach (var evt in events)
                {
                    string newStatus = DetermineEventStatus(evt, now);
                    
                    if (evt.trangThai != newStatus)
                    {
                        evt.trangThai = newStatus;
                        hasChanges = true;
                        _logger.LogInformation($"Cập nhật trạng thái sự kiện {evt.maSuKien}: {newStatus}");
                    }
                }

                // Lưu thay đổi vào database nếu có
                if (hasChanges)
                {
                    await dbContext.SaveChangesAsync();
                    _logger.LogInformation("Đã lưu cập nhật trạng thái sự kiện vào database");
                }
            }
        }

        /// <summary>
        /// Xác định trạng thái sự kiện dựa trên thời gian hiện tại
        /// </summary>
        private string DetermineEventStatus(SuKienHienMau evt, DateTime currentTime)
        {
            // Nếu không có thời gian, giữ nguyên trạng thái
            if (!evt.thoiGianBatDau.HasValue || !evt.thoiGianKetThuc.HasValue)
            {
                return evt.trangThai ?? "Sắp diễn ra";
            }

            // Nếu đã vượt quá thời gian kết thúc
            if (currentTime > evt.thoiGianKetThuc.Value)
            {
                return "Đã kết thúc";
            }

            // Nếu đã đến thời gian bắt đầu nhưng chưa kết thúc
            if (currentTime >= evt.thoiGianBatDau.Value && currentTime <= evt.thoiGianKetThuc.Value)
            {
                return "Đang diễn ra";
            }

            // Nếu chưa đến thời gian bắt đầu
            return "Sắp diễn ra";
        }
    }
}
