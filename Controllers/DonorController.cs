using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using QuanLyHienMau.Models;
using QuanLyHienMau.Data;
using QuanLyHienMau.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace QuanLyHienMau.Controllers;

public class DonorController : Controller
{
    private readonly ApplicationDbContext _context;

    public DonorController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Dashboard tổng quan cho Donor
    public async Task<IActionResult> Index(DateTime? tuNgay, DateTime? denNgay)
    {
        string maNguoiHien = HttpContext.Session.GetString("UserId");

        if (string.IsNullOrEmpty(maNguoiHien))
        {
            return RedirectToAction("Login", "Account");
        }
        
        var donor = await _context.Donor
            .Include(d => d.User)
            .Include(d => d.LichSuHienMau)
            .Include(d => d.ToKhaiSucKhoe)
                .ThenInclude(t => t.LichHien)
            .FirstOrDefaultAsync(d => d.maNguoiHien == maNguoiHien);

        if (donor == null)
        {
            return NotFound();
        }

        var lichSuHienMau = donor.LichSuHienMau ?? new List<LichSuHienMau>();
        var soLanHien = lichSuHienMau.Count();
        var tongLuongMau = lichSuHienMau.Sum(l => l.luongMauHien ?? 0);

        bool canDonate = true;
        
        // Kiểm tra người hiến máu có bị cấm vĩnh viễn do bệnh lây nhiễm không
        var bannedDonation = lichSuHienMau
            .FirstOrDefault(l => l.trangthai == 0 && !string.IsNullOrEmpty(l.ghichu) && (l.ghichu.Contains("Nhiễm HIV/AIDS") || l.ghichu.Contains("Viêm gan B") || l.ghichu.Contains("Viêm gan C") || l.ghichu.Contains("Giang mai")));

        if (bannedDonation != null)
        {
            canDonate = false;
            ViewBag.IsBanned = true;
            ViewBag.BannedReason = $"Chưa đủ điều kiện hiến máu ({bannedDonation.ghichu.Replace("Không đủ yêu cầu: ", "").Trim()})";
            ViewBag.HasActiveAppointment = false;
        }
        else
        {
            ViewBag.IsBanned = false;

            // Kiểm tra điều kiện 84 ngày (chỉ tính những lần thực sự có lấy máu)
            var lastDonation = lichSuHienMau
                .Where(l => l.luongMauHien.HasValue && l.luongMauHien > 0)
                .OrderByDescending(l => l.ngayHien)
                .FirstOrDefault();

            if (lastDonation != null && lastDonation.ngayHien.HasValue)
            {
                var daysSinceDonation = (DateTime.Now - lastDonation.ngayHien.Value).Days;
                canDonate = daysSinceDonation >= 84; // 12 tuần = 84 ngày
                ViewBag.DaysSinceDonation = daysSinceDonation;
                ViewBag.DaysRemaining = Math.Max(0, 84 - daysSinceDonation);
            }

            // Kiểm tra xem donor có lịch hẹn hiện tại không (tờ khai sức khỏe chưa hủy)
            var toKhaiHienTai = donor.ToKhaiSucKhoe?
                    .FirstOrDefault(t =>
                        (t.LichHien == null || (t.LichHien.trangThai != 5 && t.LichHien.trangThai != -1))
                        && (t.KhungThoiGian == null || t.KhungThoiGian.thoiGianDong > DateTime.Now));

            if (toKhaiHienTai != null)
            {
                canDonate = false; // Không được đăng ký sự kiện nếu đã có lịch hẹn sắp tới
                ViewBag.HasActiveAppointment = true;
                ViewBag.ActiveAppointmentTime = toKhaiHienTai.ngayKhai?.ToString("dd/MM/yyyy HH:mm");
            }
            else
            {
                ViewBag.HasActiveAppointment = false;
            }
        }
        
        ViewBag.CanDonate = canDonate;

        var query = _context.SuKienHienMau
            .Include(s => s.KhungThoiGian)
            .AsQueryable();

        if (tuNgay.HasValue)
        {
            query = query.Where(s => s.thoiGianBatDau >= tuNgay.Value);
        }
        if (denNgay.HasValue)
        {
            query = query.Where(s => s.thoiGianKetThuc <= denNgay.Value);
        }

        var suKienHienMau = await query.OrderByDescending(s => s.thoiGianBatDau).ToListAsync();

        ViewBag.TuNgay = tuNgay?.ToString("yyyy-MM-dd");
        ViewBag.DenNgay = denNgay?.ToString("yyyy-MM-dd");

        var viewModel = new DonorDashboardViewModel
        {
            Donor = donor,
            SoLanHienMau = soLanHien,
            TongLuongMau = tongLuongMau,
            NhomMau = donor.nhomMau ?? "Chưa cập nhật",
            LichSuHienMau = lichSuHienMau.OrderByDescending(l => l.ngayHien).ToList(),
            SuKienHienMau = suKienHienMau.ToList()
        };

        return View(viewModel);
    }

    private async Task PopulateDonorStatusAsync(string maNguoiHien)
    {
        var donor = await _context.Donor
            .Include(d => d.LichSuHienMau)
            .Include(d => d.ToKhaiSucKhoe)
                .ThenInclude(t => t.LichHien)
            .FirstOrDefaultAsync(d => d.maNguoiHien == maNguoiHien);

        if (donor != null)
        {
            var lichSuHienMau = donor.LichSuHienMau ?? new List<LichSuHienMau>();

            bool canDonate = true;
            
            var bannedDonation = lichSuHienMau
                .FirstOrDefault(l => l.trangthai == 0 && !string.IsNullOrEmpty(l.ghichu) && (l.ghichu.Contains("Nhiễm HIV/AIDS") || l.ghichu.Contains("Viêm gan B") || l.ghichu.Contains("Viêm gan C") || l.ghichu.Contains("Giang mai")));

            if (bannedDonation != null)
            {
                canDonate = false;
                ViewBag.IsBanned = true;
                ViewBag.BannedReason = $"Chưa đủ điều kiện hiến máu ({bannedDonation.ghichu.Replace("Không đủ yêu cầu: ", "").Trim()})";
                ViewBag.HasActiveAppointment = false;
            }
            else
            {
                ViewBag.IsBanned = false;

                var lastDonation = lichSuHienMau
                    .Where(l => l.luongMauHien.HasValue && l.luongMauHien > 0)
                    .OrderByDescending(l => l.ngayHien)
                    .FirstOrDefault();

                if (lastDonation != null && lastDonation.ngayHien.HasValue)
                {
                    var daysSinceDonation = (DateTime.Now - lastDonation.ngayHien.Value).Days;
                    canDonate = daysSinceDonation >= 84;
                    ViewBag.DaysRemaining = Math.Max(0, 84 - daysSinceDonation);
                }

                var toKhaiHienTai = donor.ToKhaiSucKhoe?.FirstOrDefault(t => t.LichHien == null || (t.LichHien.trangThai != 5 && t.LichHien.trangThai != -1));
                if (toKhaiHienTai != null)
                {
                    canDonate = false;
                    ViewBag.HasActiveAppointment = true;
                }
                else
                {
                    ViewBag.HasActiveAppointment = false;
                }
            }
            
            ViewBag.CanDonate = canDonate;
        }
    }

    // Danh sách lịch hiến máu sắp tới
    public async Task<IActionResult> DonationSchedule()
    {
        string maNguoiHien = HttpContext.Session.GetString("UserId");

        if (string.IsNullOrEmpty(maNguoiHien))
        {
            return RedirectToAction("Login", "Account");
        }
        
        await PopulateDonorStatusAsync(maNguoiHien);

        // Lấy danh sách tất cả các tờ khai đã đăng ký, bao gồm cả lịch đã qua
        var danhSachDangKy = await _context.ToKhaiSucKhoe
            .Include(t => t.KhungThoiGian)
                .ThenInclude(k => k.SuKienHienMau)
            .Include(t => t.LichHien)
            .Where(t => t.maNguoiHien == maNguoiHien
                        && t.KhungThoiGian != null
                        && (t.LichHien == null || (t.LichHien.trangThai != 5 && t.LichHien.trangThai != -1)))
            .OrderByDescending(t => t.KhungThoiGian.thoiGianMo)
            .ToListAsync();

        // Diagnostic: also fetch expired bookings for this donor (to help debug hidden registrations)
        var expiredBookings = await _context.ToKhaiSucKhoe
            .Include(t => t.KhungThoiGian)
            .Include(t => t.LichHien)
            .Where(t => t.maNguoiHien == maNguoiHien 
                        && t.KhungThoiGian != null 
                        && t.KhungThoiGian.thoiGianDong <= DateTime.Now
                        && (t.LichHien == null || (t.LichHien.trangThai != 5 && t.LichHien.trangThai != -1)))
            .OrderByDescending(t => t.KhungThoiGian.thoiGianMo)
            .ToListAsync();

        ViewBag.ExpiredBookings = expiredBookings;

        return View(danhSachDangKy);
    }

    // Hủy lịch đăng ký hiến máu
    [HttpPost]
    public async Task<IActionResult> CancelBooking(string maToKhai)
    {
        var toKhai = await _context.ToKhaiSucKhoe.Include(t => t.LichHien).FirstOrDefaultAsync(t => t.maToKhai == maToKhai);
        if (toKhai != null)
        {
            if (!string.IsNullOrEmpty(toKhai.maKhungThoiGian))
            {
                var khungThoiGian = await _context.KhungThoiGian.FirstOrDefaultAsync(k => k.maKhungThoiGian == toKhai.maKhungThoiGian);
                if (khungThoiGian != null && (khungThoiGian.soNguoiDaDat ?? 0) > 0)
                {
                    khungThoiGian.soNguoiDaDat--;
                    _context.KhungThoiGian.Update(khungThoiGian);
                }
            }
            
            if (toKhai.LichHien != null)
            {
                toKhai.LichHien.trangThai = -1; // Đánh dấu là Hủy thay vì xóa
                _context.Set<LichHien>().Update(toKhai.LichHien);
            }
            
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Đã hủy lịch đăng ký hiến máu thành công!";
        }
        return RedirectToAction("DonationSchedule");
    }

    // Xóa các lịch đã qua (dành cho Donor) — xóa ToKhai, LichHien và các bản ghi liên quan (PhieuSangLoc, DonViMau)
    [HttpPost]
    public async Task<IActionResult> PurgePastBookings()
    {
        string maNguoiHien = HttpContext.Session.GetString("UserId");

        if (string.IsNullOrEmpty(maNguoiHien))
        {
            return RedirectToAction("Login", "Account");
        }

        try
        {
            // Lấy các tờ khai của người hiến mà khung thời gian đã kết thúc
            var expiredToKhai = await _context.ToKhaiSucKhoe
                .Include(t => t.KhungThoiGian)
                .Include(t => t.LichHien)
                .Where(t => t.maNguoiHien == maNguoiHien && t.KhungThoiGian != null && t.KhungThoiGian.thoiGianDong <= DateTime.Now)
                .ToListAsync();

            int removedCount = 0;

            foreach (var tk in expiredToKhai)
            {
                // Nếu có LichHien liên quan, xóa các PhieuSangLoc và DonViMau trước khi xóa LichHien
                if (tk.LichHien != null)
                {
                    var lich = tk.LichHien;

                    // Xóa DonViMau liên quan đến PhieuSangLoc của lịch này
                    var phieu = await _context.Set<PhieuSangLoc>().FirstOrDefaultAsync(p => p.malichhien == lich.maLichHien);
                    if (phieu != null)
                    {
                        var donViList = await _context.Set<DonViMau>().Where(dv => dv.maphieu == phieu.maphieu).ToListAsync();
                        if (donViList.Any()) _context.Set<DonViMau>().RemoveRange(donViList);

                        _context.Set<PhieuSangLoc>().Remove(phieu);
                    }

                    _context.Set<LichHien>().Remove(lich);
                }

                _context.ToKhaiSucKhoe.Remove(tk);
                removedCount++;
            }

            if (removedCount > 0)
            {
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Đã xóa {removedCount} lịch đã qua khỏi hệ thống.";
            }
            else
            {
                TempData["SuccessMessage"] = "Không tìm thấy lịch đã qua để xóa.";
            }
        }
        catch (Exception ex)
        {
            var inner = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
            TempData["ErrorMessage"] = "Lỗi khi xóa lịch đã qua: " + inner;
        }

        return RedirectToAction("DonationSchedule");
    }

    // Lịch sử hiến máu
    public async Task<IActionResult> DonationHistory()
    {
        string maNguoiHien = HttpContext.Session.GetString("UserId");

        if (string.IsNullOrEmpty(maNguoiHien))
        {
            return RedirectToAction("Login", "Account");
        }
        
        await PopulateDonorStatusAsync(maNguoiHien);

        var lichSu = await _context.LichSuHienMau
            .Include(l => l.Donor)
            .ThenInclude(d => d.User)
            .Include(l => l.SuKienHienMau)
            .Where(l => l.maNguoiHien == maNguoiHien)
            .OrderByDescending(l => l.ngayHien)
            .ToListAsync();

        return View(lichSu);
    }

    // Hồ sơ cá nhân
    public async Task<IActionResult> Profile()
    {
        string maNguoiHien = HttpContext.Session.GetString("UserId");

        if (string.IsNullOrEmpty(maNguoiHien))
        {
            return RedirectToAction("Login", "Account");
        }
        
        await PopulateDonorStatusAsync(maNguoiHien);

        var donor = await _context.Donor
            .Include(d => d.User)
            .FirstOrDefaultAsync(d => d.maNguoiHien == maNguoiHien);

        if (donor == null)
        {
            return NotFound();
        }

        return View(donor);
    }

    // Cập nhật hồ sơ cá nhân
    [HttpPost]
    public async Task<IActionResult> UpdateProfile(string hoTen, string email, string cccd, DateTime ngaySinh, bool gioiTinh, string soDienThoai, string diaChi, string nhomMau, double? chieuCao, double? CanNang, string? matKhauHienTai, string? matKhauMoi)
    {
        string maNguoiHien = HttpContext.Session.GetString("UserId");

        if (string.IsNullOrEmpty(maNguoiHien))
        {
            return RedirectToAction("Login", "Account");
        }
        
        var donor = await _context.Donor
            .Include(d => d.User)
            .FirstOrDefaultAsync(d => d.maNguoiHien == maNguoiHien);

        if (donor != null && donor.User != null)
        {
            // Kiểm tra và cập nhật email
            if (!string.IsNullOrEmpty(email) && email != donor.User.tenDangNhap)
            {
                if (!email.EndsWith("@gmail.com"))
                {
                    TempData["ErrorMessage"] = "Email phải có định dạng @gmail.com!";
                    return RedirectToAction("Profile");
                }

                var emailExists = await _context.User.AnyAsync(u => u.tenDangNhap == email && u.maNguoiDung != donor.User.maNguoiDung);
                if (emailExists)
                {
                    TempData["ErrorMessage"] = "Email này đã được sử dụng bởi tài khoản khác!";
                    return RedirectToAction("Profile");
                }
                donor.User.tenDangNhap = email;
                HttpContext.Session.SetString("UserName", email);
            }

            // Kiểm tra và xử lý đổi mật khẩu nếu có nhập thông tin
            if (!string.IsNullOrEmpty(matKhauHienTai) || !string.IsNullOrEmpty(matKhauMoi))
            {
                if (string.IsNullOrEmpty(matKhauHienTai) || string.IsNullOrEmpty(matKhauMoi))
                {
                    TempData["ErrorMessage"] = "Vui lòng nhập đầy đủ mật khẩu hiện tại và mật khẩu mới để đổi mật khẩu!";
                    return RedirectToAction("Profile");
                }

                if (donor.User.matKhau != matKhauHienTai)
                {
                    TempData["ErrorMessage"] = "Mật khẩu hiện tại không chính xác!";
                    return RedirectToAction("Profile");
                }

                // Validate mật khẩu mới giống như bên AccountController
                if (matKhauMoi.Length < 6 || !System.Text.RegularExpressions.Regex.IsMatch(matKhauMoi, @"\d") || !System.Text.RegularExpressions.Regex.IsMatch(matKhauMoi, @"[a-zA-Z]"))
                {
                    TempData["ErrorMessage"] = "Mật khẩu mới phải có ít nhất 6 ký tự, chứa ít nhất 1 chữ số (0-9) và 1 chữ cái (a-z, A-Z)!";
                    return RedirectToAction("Profile");
                }

                donor.User.matKhau = matKhauMoi;
            }

            donor.User.hoTen = hoTen;
            donor.User.cccd = cccd;
            donor.User.ngaySinh = ngaySinh;
            donor.User.gioiTinh = gioiTinh;
            donor.User.soDienThoai = soDienThoai;
            donor.User.diaChi = diaChi;

            donor.nhomMau = nhomMau;
            donor.chieuCao = (int?)chieuCao;
            donor.CanNang = CanNang;

            _context.Update(donor);
            await _context.SaveChangesAsync();
            
            TempData["SuccessMessage"] = "Cập nhật hồ sơ thành công!";
        }

        return RedirectToAction("Profile");
    }

    // Hiển thị form tờ khai sức khỏe
    public async Task<IActionResult> HealthDeclaration(string maSuKien)
    {
        try
        {
            string maNguoiHien = HttpContext.Session.GetString("UserId");

            if (string.IsNullOrEmpty(maNguoiHien))
            {
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return Content("<div class='text-center py-5 text-danger'><i class='bi bi-box-arrow-in-right fs-1'></i><h5 class='mt-3'>Phiên đăng nhập đã hết hạn!</h5><p>Vui lòng tải lại trang và đăng nhập lại.</p></div>", "text/html");
                }
                return RedirectToAction("Login", "Account");
            }

            var donor = await _context.Donor
                .Include(d => d.User)
                .Include(d => d.LichSuHienMau)
                .Include(d => d.ToKhaiSucKhoe)
                    .ThenInclude(t => t.LichHien)
                .FirstOrDefaultAsync(d => d.maNguoiHien == maNguoiHien);

            if (donor == null)
            {
                return Content("<div class='text-center py-5 text-danger'><i class='bi bi-person-x fs-1'></i><h5 class='mt-3'>Không tìm thấy dữ liệu!</h5><p>Tài khoản của bạn chưa được liên kết hồ sơ người hiến máu.</p></div>", "text/html");
            }

            maSuKien = maSuKien?.Trim();
            var suKien = await _context.SuKienHienMau
                .FirstOrDefaultAsync(s => s.maSuKien == maSuKien);

            if (suKien == null)
            {
                // Tìm kiếm linh hoạt hơn (bỏ qua khoảng trắng vô tình có trong Database)
                var allSuKien = await _context.SuKienHienMau.ToListAsync();
                suKien = allSuKien.FirstOrDefault(s => s.maSuKien?.Trim() == maSuKien);
                
                if (suKien == null)
                {
                    return Content($"<div class='text-center py-5 text-warning'><i class='bi bi-search fs-1'></i><h5 class='mt-3'>Không tìm thấy sự kiện!</h5><p>Mã sự kiện '{maSuKien}' không tồn tại hoặc đã bị xóa.</p></div>", "text/html");
                }
            }

            // Lấy danh sách khung thời gian của sự kiện này
            var danhSachKhung = await _context.KhungThoiGian
                .Where(k => k.maSuKien == suKien.maSuKien)
                .ToListAsync();

            var danhSachKhungDisplay = danhSachKhung.Select(k => new KhungThoiGianDisplay
            {
                MaKhungThoiGian = k.maKhungThoiGian,
                GioMoGioDong = $"{k.thoiGianMo?.ToString("dd/MM/yyyy")} | {k.thoiGianMo?.ToString("HH:mm")} - {k.thoiGianDong?.ToString("HH:mm")}",
                SoNguoiToiDa = k.soNguoiToiDa ?? 0,
                SoNguoiDaDat = k.soNguoiDaDat ?? 0,
                CoSan = (k.soNguoiDaDat ?? 0) < (k.soNguoiToiDa ?? 0)
            }).ToList();

            var toKhaiCu = await _context.ToKhaiSucKhoe
                .Include(t => t.KhungThoiGian)
                    .ThenInclude(k => k.SuKienHienMau)
                .Include(t => t.LichHien)
                .Where(t => t.maNguoiHien == maNguoiHien && (t.LichHien == null || (t.LichHien.trangThai != 5 && t.LichHien.trangThai != -1)))
                .OrderByDescending(t => t.maToKhai)
                .FirstOrDefaultAsync();

            // Giá trị mặc định cho 5 câu hỏi
            bool coKhoeHom = true;
            bool coUongRuouBia = true;
            bool coSotHoCuaTho = true;
            bool coDauDauChoMat = true;
            bool coDangUongThuoc = true;
            string maKhungThoiGianChon = "";

            // Nếu đã nộp tờ khai trước đó, tải dữ liệu đã lưu
            if (toKhaiCu != null)
            {
                coKhoeHom = toKhaiCu.cau1 ?? true;
                coUongRuouBia = toKhaiCu.cau2 ?? false;
                coSotHoCuaTho = toKhaiCu.cau3 ?? false;
                coDauDauChoMat = toKhaiCu.cau4 ?? false;
                coDangUongThuoc = toKhaiCu.cau5 ?? false;
                maKhungThoiGianChon = toKhaiCu.maKhungThoiGian ?? "";
            }

            // Kiểm tra xem donor có lịch hẹn hiện tại không
            var toKhaiHienTai = donor.ToKhaiSucKhoe?
                .FirstOrDefault(t =>
                    (t.LichHien == null || (t.LichHien.trangThai != 5 && t.LichHien.trangThai != -1))
                    && (t.KhungThoiGian == null || t.KhungThoiGian.thoiGianDong > DateTime.Now));

            // Chỉ hiển thị lịch hẹn nếu nó không phải cho sự kiện này
            bool hasActiveAppointment = false;
            if (toKhaiHienTai != null && toKhaiHienTai.KhungThoiGian?.SuKienHienMau?.maSuKien != suKien.maSuKien)
            {
                hasActiveAppointment = true;
            }

            var bannedDonation = donor.LichSuHienMau?
                .FirstOrDefault(l => l.trangthai == 0 && !string.IsNullOrEmpty(l.ghichu) && (l.ghichu.Contains("Nhiễm HIV/AIDS") || l.ghichu.Contains("Viêm gan B") || l.ghichu.Contains("Viêm gan C") || l.ghichu.Contains("Giang mai")));

            if (bannedDonation != null)
            {
                ViewBag.IsBanned = true;
                ViewBag.BannedReason = $"Chưa đủ điều kiện hiến máu ({bannedDonation.ghichu.Replace("Không đủ yêu cầu: ", "").Trim()})";
            }
            else
            {
                ViewBag.IsBanned = false;
            }

            var viewModel = new HealthDeclarationViewModel
            {
                MaNguoiHien = maNguoiHien,
                HoTen = donor.User?.hoTen ?? "Chưa cập nhật",
                NgaySinh = donor.User?.ngaySinh ?? DateTime.Now,
                CCCD = donor.User?.cccd ?? "Chưa cập nhật",
                DiaChi = donor.User?.diaChi ?? "Chưa cập nhật",
                MaSuKien = suKien.maSuKien,
                TenSuKien = suKien.tenSuKien ?? "Sự kiện hiến máu",
                ThoiGianBatDau = suKien.thoiGianBatDau ?? DateTime.Now,
                ThoiGianKetThuc = suKien.thoiGianKetThuc ?? DateTime.Now,
                ChieuCao = donor.chieuCao ?? 0,
                CanNang = donor.CanNang ?? 0,
                CoKhoeHom = coKhoeHom,
                CoUongRuouBia = coUongRuouBia,
                CoSotHoCuaTho = coSotHoCuaTho,
                CoDauDauChoMat = coDauDauChoMat,
                CoDangUongThuoc = coDangUongThuoc,
                MaKhungThoiGian = maKhungThoiGianChon,
                TrangThai = toKhaiCu != null ? "Đã nộp" : "Chưa nộp",
                DanhSachKhungThoiGian = danhSachKhungDisplay,
                HasActiveAppointment = hasActiveAppointment,
                ActiveAppointmentTime = toKhaiHienTai?.ngayKhai?.ToString("dd/MM/yyyy HH:mm") ?? string.Empty
            };

            return View(viewModel);
        }
        catch (Exception ex)
        {
            // Bắt mọi lỗi 500 và trả về nội dung trực tiếp trên Modal
            return Content($"<div class='text-center py-5 text-danger'><i class='bi bi-bug fs-1'></i><h5 class='mt-3'>Đã xảy ra lỗi hệ thống!</h5><p>{ex.Message}</p></div>", "text/html");
        }
    }

    // Nộp tờ khai sức khỏe
    [HttpPost]
    public async Task<IActionResult> SubmitHealthDeclaration(HealthDeclarationViewModel model)
    {
        string maNguoiHien = HttpContext.Session.GetString("UserId");

        if (string.IsNullOrEmpty(maNguoiHien))
        {
            return RedirectToAction("Login", "Account");
        }

        try
        {
            // Kiểm tra xem người hiến có bị cấm vĩnh viễn không
            var donorStatus = await _context.Donor
                .Include(d => d.LichSuHienMau)
                .FirstOrDefaultAsync(d => d.maNguoiHien == maNguoiHien);
                
            if (donorStatus != null && donorStatus.LichSuHienMau != null)
            {
                var bannedDonation = donorStatus.LichSuHienMau
                    .FirstOrDefault(l => l.trangthai == 0 && !string.IsNullOrEmpty(l.ghichu) && (l.ghichu.Contains("Nhiễm HIV/AIDS") || l.ghichu.Contains("Viêm gan B") || l.ghichu.Contains("Viêm gan C") || l.ghichu.Contains("Giang mai")));
                
                if (bannedDonation != null)
                {
                    TempData["ErrorMessage"] = $"Bạn {bannedDonation.ghichu.Replace("Không đủ yêu cầu: ", "").Trim()}!";
                    return RedirectToAction("Index");
                }
            }

            // Kiểm tra xem người hiến đã có lịch hẹn chưa (tờ khai sức khỏe)
            var toKhaiHienTai = await _context.ToKhaiSucKhoe
                .Include(t => t.KhungThoiGian)
                    .ThenInclude(k => k.SuKienHienMau)
                .Include(t => t.LichHien)
                .Where(t => t.maNguoiHien == maNguoiHien
                            && (t.LichHien == null || (t.LichHien.trangThai != 5 && t.LichHien.trangThai != -1))
                            && (t.KhungThoiGian == null || t.KhungThoiGian.thoiGianDong > DateTime.Now))
                .FirstOrDefaultAsync();

            // Nếu có ToKhaiSucKhoe nhưng không phải cho sự kiện này → Từ chối
            if (toKhaiHienTai != null && toKhaiHienTai.KhungThoiGian?.SuKienHienMau?.maSuKien != model.MaSuKien)
            {
                TempData["ErrorMessage"] = "Bạn đã có một lịch hẹn hiến máu. Vui lòng hoàn thành hoặc hủy lịch hẹn hiện tại trước khi đăng ký sự kiện mới!";
                return RedirectToAction("Index");
            }

            // Kiểm tra xem người dùng có chọn khung thời gian không
            if (string.IsNullOrEmpty(model.MaKhungThoiGian))
            {
                TempData["ErrorMessage"] = "Vui lòng chọn khung thời gian hiến máu!";
                return RedirectToAction("HealthDeclaration", new { maSuKien = model.MaSuKien });
            }

            // Kiểm tra sức chứa của khung thời gian
            var khungThoiGian = await _context.KhungThoiGian
                .FirstOrDefaultAsync(k => k.maKhungThoiGian == model.MaKhungThoiGian);

            if (khungThoiGian == null)
            {
                TempData["ErrorMessage"] = "Khung thời gian không tồn tại!";
                return RedirectToAction("HealthDeclaration", new { maSuKien = model.MaSuKien });
            }

            // Kiểm tra xem khung thời gian đã hết chỗ chưa
            if ((khungThoiGian.soNguoiDaDat ?? 0) >= (khungThoiGian.soNguoiToiDa ?? 0))
            {
                TempData["ErrorMessage"] = $"Khung thời gian {khungThoiGian.thoiGianMo?.ToString("HH:mm")} - {khungThoiGian.thoiGianDong?.ToString("HH:mm")} đã hết chỗ. Vui lòng chọn khung thời gian khác!";
                return RedirectToAction("HealthDeclaration", new { maSuKien = model.MaSuKien });
            }

            var toKhaiCu = await _context.ToKhaiSucKhoe
                .Include(t => t.LichHien)
                .Where(t => t.maNguoiHien == maNguoiHien && (t.LichHien == null || (t.LichHien.trangThai != 5 && t.LichHien.trangThai != -1)))
                .OrderByDescending(t => t.maToKhai)
                .FirstOrDefaultAsync();

            ToKhaiSucKhoe toKhai;
            bool isNewOrChanged = false;

            if (toKhaiCu != null)
            {
                toKhai = toKhaiCu;
                isNewOrChanged = toKhai.maKhungThoiGian != model.MaKhungThoiGian;
                // Nếu thay đổi khung thời gian, giảm số người ở khung cũ
                if (!string.IsNullOrEmpty(toKhai.maKhungThoiGian) && toKhai.maKhungThoiGian != model.MaKhungThoiGian)
                {
                    var khungCu = await _context.KhungThoiGian
                        .FirstOrDefaultAsync(k => k.maKhungThoiGian == toKhai.maKhungThoiGian);
                    if (khungCu != null && khungCu.soNguoiDaDat > 0)
                    {
                        khungCu.soNguoiDaDat--;
                        _context.KhungThoiGian.Update(khungCu);
                    }
                }
            }
            else
            {
                toKhai = new ToKhaiSucKhoe
                {
                    maToKhai = "TK_" + maNguoiHien + "_" + DateTime.Now.Ticks,
                    maNguoiHien = maNguoiHien
                };
                isNewOrChanged = true;
            }

            // Cập nhật khung thời gian
            toKhai.maKhungThoiGian = model.MaKhungThoiGian;

            // Cập nhật các câu hỏi sức khỏe
            toKhai.cau1 = model.CoKhoeHom;
            toKhai.cau2 = model.CoUongRuouBia;
            toKhai.cau3 = model.CoSotHoCuaTho;
            toKhai.cau4 = model.CoDauDauChoMat;
            toKhai.cau5 = model.CoDangUongThuoc;

            // Cập nhật chiều cao, cân nặng trực tiếp vào hồ sơ Donor
            var donor = await _context.Donor.FirstOrDefaultAsync(d => d.maNguoiHien == maNguoiHien);
            if (donor != null)
            {
                donor.chieuCao = model.ChieuCao;
                donor.CanNang = model.CanNang;
                _context.Donor.Update(donor);
            }

            toKhai.ngayKhai = DateTime.Now; // Đánh dấu là Đã Nộp

            if (toKhaiCu == null)
            {
                _context.ToKhaiSucKhoe.Add(toKhai);
                
                var allLichHienIds = await _context.Set<LichHien>()
                    .Where(l => l.maLichHien.StartsWith("LH"))
                    .Select(l => l.maLichHien)
                    .ToListAsync();
                int nextId = 1;
                if (allLichHienIds.Any())
                {
                    nextId = allLichHienIds
                        .Select(id => int.TryParse(id.Substring(2), out int num) ? num : 0)
                        .DefaultIfEmpty(0)
                        .Max() + 1;
                }
                string newMaLichHien = "LH" + nextId.ToString("D3");

                var lichHien = new LichHien 
                {
                    maLichHien = newMaLichHien,
                    maToKhai = toKhai.maToKhai,
                    trangThai = 0
                };
                _context.Set<LichHien>().Add(lichHien);
            }
            else
            {
                _context.ToKhaiSucKhoe.Update(toKhai);
                
                if (toKhaiCu.LichHien != null)
                {
                    toKhaiCu.LichHien.trangThai = 0; // khôi phục trạng thái chờ xử lý nếu trước đó đã hủy
                    _context.Set<LichHien>().Update(toKhaiCu.LichHien);
                }
                else
                {
                    var allLichHienIds = await _context.Set<LichHien>()
                        .Where(l => l.maLichHien.StartsWith("LH"))
                        .Select(l => l.maLichHien)
                        .ToListAsync();
                    int nextId = 1;
                    if (allLichHienIds.Any())
                    {
                        nextId = allLichHienIds
                            .Select(id => int.TryParse(id.Substring(2), out int num) ? num : 0)
                            .DefaultIfEmpty(0)
                            .Max() + 1;
                    }
                    string newMaLichHien = "LH" + nextId.ToString("D3");

                    var lichHien = new LichHien 
                    {
                        maLichHien = newMaLichHien,
                        maToKhai = toKhai.maToKhai,
                        trangThai = 0
                    };
                    _context.Set<LichHien>().Add(lichHien);
                }
            }

            // Tăng số lượng đã đặt nếu là nộp mới hoặc thay đổi khung giờ
            if (isNewOrChanged)
            {
                khungThoiGian.soNguoiDaDat = (khungThoiGian.soNguoiDaDat ?? 0) + 1;
                _context.KhungThoiGian.Update(khungThoiGian);
            }

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Nộp tờ khai sức khỏe thành công!";
            return RedirectToAction("DonationSchedule");
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = "Có lỗi xảy ra: " + ex.Message;
            return RedirectToAction("HealthDeclaration", new { maSuKien = model.MaSuKien });
        }
    }

    // API lấy danh sách khung thời gian
    [HttpGet]
    public async Task<IActionResult> GetKhungThoiGian(string maSuKien)
    {
        try
        {
            var danhSachKhung = await _context.KhungThoiGian
                .Where(k => k.maSuKien == maSuKien)
                .ToListAsync();

            var result = danhSachKhung.Select(k => new
            {
                maKhungThoiGian = k.maKhungThoiGian,
                gioMoGioDong = $"{k.thoiGianMo?.ToString("dd/MM/yyyy")} | {k.thoiGianMo?.ToString("HH:mm")} - {k.thoiGianDong?.ToString("HH:mm")}",
                soNguoiToiDa = k.soNguoiToiDa ?? 0,
                soNguoiDaDat = k.soNguoiDaDat ?? 0,
                coSan = (k.soNguoiDaDat ?? 0) < (k.soNguoiToiDa ?? 0),
                trangThai = (k.soNguoiDaDat ?? 0) >= (k.soNguoiToiDa ?? 0) ? "Hết chỗ" : $"Còn {(k.soNguoiToiDa ?? 0) - (k.soNguoiDaDat ?? 0)} chỗ"
            }).ToList();

            return Json(result);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // Quản lý khung thời gian hiến máu
    public async Task<IActionResult> TimeSlotManagement(string? maSuKien)
    {
        string maNguoiHien = HttpContext.Session.GetString("UserId");

        if (string.IsNullOrEmpty(maNguoiHien))
        {
            return RedirectToAction("Login", "Account");
        }

        try
        {
            // Lấy danh sách sự kiện
            var danhSachSuKien = await _context.SuKienHienMau
                .Where(s => s.trangThai == "Sắp diễn ra" || s.trangThai == "Đang diễn ra")
                .OrderByDescending(s => s.thoiGianBatDau)
                .ToListAsync();

            ViewBag.DanhSachSuKien = danhSachSuKien;
            ViewBag.MaSuKienDangChon = maSuKien;

            // Nếu đã chọn sự kiện, hiển thị khung thời gian
            List<KhungThoiGian> danhSachKhungThoiGian = new List<KhungThoiGian>();
            
            if (!string.IsNullOrEmpty(maSuKien))
            {
                danhSachKhungThoiGian = await _context.KhungThoiGian
                    .Where(k => k.maSuKien == maSuKien)
                    .OrderBy(k => k.thoiGianMo)
                    .ToListAsync();
            }

            return View(danhSachKhungThoiGian);
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Lỗi: {ex.Message}";
            return RedirectToAction("Index");
        }
    }

    // Cập nhật khung thời gian
    [HttpPost]
    public async Task<IActionResult> UpdateTimeSlot(string maKhungThoiGian, int soNguoiDaDat)
    {
        try
        {
            var khungThoiGian = await _context.KhungThoiGian
                .FirstOrDefaultAsync(k => k.maKhungThoiGian == maKhungThoiGian);

            if (khungThoiGian == null)
            {
                return Json(new { success = false, message = "Khung thời gian không tồn tại!" });
            }

            // Kiểm tra số người không vượt quá tối đa
            if (soNguoiDaDat > khungThoiGian.soNguoiToiDa)
            {
                return Json(new { success = false, message = $"Số người đã đặt không được vượt quá {khungThoiGian.soNguoiToiDa}" });
            }

            khungThoiGian.soNguoiDaDat = soNguoiDaDat;
            _context.KhungThoiGian.Update(khungThoiGian);
            await _context.SaveChangesAsync();

            return Json(new { 
                success = true, 
                message = "Cập nhật thành công!",
                coSan = soNguoiDaDat < khungThoiGian.soNguoiToiDa,
                trangThai = soNguoiDaDat >= khungThoiGian.soNguoiToiDa ? "Hết chỗ" : $"Còn {khungThoiGian.soNguoiToiDa - soNguoiDaDat} chỗ"
            });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
