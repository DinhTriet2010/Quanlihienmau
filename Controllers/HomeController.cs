using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using QuanLyHienMau.Models;
using QuanLyHienMau.Data;
using Microsoft.EntityFrameworkCore;

namespace QuanLyHienMau.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var userId = HttpContext.Session.GetString("UserId");
        var fullName = HttpContext.Session.GetString("FullName");

        ViewBag.FullName = fullName;

        if (!string.IsNullOrEmpty(userId))
        {
            // Lấy lịch sử hiến máu gần nhất
            var lastDonation = await _context.LichSuHienMau
                .Where(l => l.maNguoiHien == userId)
                .OrderByDescending(l => l.ngayHien)
                .FirstOrDefaultAsync();

            if (lastDonation != null && lastDonation.ngayHien.HasValue)
            {
                var daysSinceDonation = (DateTime.Now - lastDonation.ngayHien.Value).Days;
                // 84 ngày = 12 tuần
                ViewBag.CanDonate = daysSinceDonation >= 84;
                ViewBag.DaysSinceDonation = daysSinceDonation;
            }
            else
            {
                ViewBag.CanDonate = true; // Lần đầu tiên có thể hiến
            }
        }

        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
