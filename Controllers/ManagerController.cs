using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using QuanLyHienMau.Models;
using QuanLyHienMau.Data;
using QuanLyHienMau.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace QuanLyHienMau.Controllers;

public class ManagerController : Controller
{
    private readonly ApplicationDbContext _context;
    private const string DEFAULT_HOSPITAL = "Bệnh Viện Trung Ương Đà Nẵng";

    public ManagerController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Hàm xác định trạng thái sự kiện dựa trên thời gian
    private string DetermineEventStatus(DateTime thoiGianBatDau, DateTime thoiGianKetThuc)
    {
        var now = DateTime.Now;
        var endOfDay = thoiGianKetThuc.Date.AddDays(1).AddTicks(-1);
        
        if (now < thoiGianBatDau)
            return "Sắp diễn ra";
        else if (now >= thoiGianBatDau && now <= endOfDay)
            return "Đang diễn ra";
        else if (now > endOfDay)
            return "Đã kết thúc";
        
        return "Sắp diễn ra";
    }

    // Hàm sinh mã khung thời gian
    private string GenerateTimeSlotCode(string maSuKien, int index)
    {
        // Tạo mã duy nhất: K1, K2, K3... (index từ 0, nên +1)
        return $"{maSuKien}_K{index + 1}";
    }

    // Dashboard tổng quan cho Manager
    public async Task<IActionResult> Index()
    {
        string maNhanVien = HttpContext.Session.GetString("UserId");

        if (string.IsNullOrEmpty(maNhanVien))
        {
            return RedirectToAction("Login", "Account");
        }
        
        var user = await _context.User.FirstOrDefaultAsync(u => u.maNguoiDung == maNhanVien);

        if (user == null || user.vaiTro != 3)
        {
            return NotFound();
        }

        // Lấy thống kê
        var totalDonors = await _context.Donor.CountAsync();
        var totalStaff = await _context.Medical_Staff.CountAsync();
        var totalEvents = await _context.SuKienHienMau.CountAsync();

        var stats = new
        {
            TotalDonors = totalDonors,
            TotalStaff = totalStaff,
            TotalEvents = totalEvents
        };

        ViewBag.Stats = stats;

        // Lấy danh sách sự kiện (chỉ 1 dòng per event, không duplicate)
        var events = await _context.SuKienHienMau
            .Include(e => e.KhungThoiGian)
            .OrderByDescending(e => e.thoiGianBatDau)
            .ToListAsync();
        
        // Remove duplicates by maSuKien
        events = events.DistinctBy(e => e.maSuKien).ToList();
        
        ViewBag.Events = events;
        
        var donatedCountDict = new Dictionary<string, int>();
        var acceptedCountDict = new Dictionary<string, int>();
        var registeredCountDict = new Dictionary<string, int>();

        var allToKhais = await _context.ToKhaiSucKhoe
            .Include(t => t.KhungThoiGian)
            .Include(t => t.LichHien)
            .Where(t => t.LichHien != null)
            .ToListAsync();

        foreach (var evt in events)
        {
            var donatedCount = await _context.LichSuHienMau
                .Where(l => l.maSuKien == evt.maSuKien)
                .CountAsync();
            donatedCountDict[evt.maSuKien] = donatedCount;

            var toKhaisOfEvent = allToKhais.Where(t => t.KhungThoiGian?.maSuKien == evt.maSuKien).ToList();
            int accepted = toKhaisOfEvent.Count(t => t.LichHien.trangThai != 0);
            int registrations = Math.Max(evt.KhungThoiGian?.Sum(k => k.soNguoiDaDat ?? 0) ?? 0, toKhaisOfEvent.Count);

            acceptedCountDict[evt.maSuKien] = accepted;
            registeredCountDict[evt.maSuKien] = registrations;
        }
        ViewBag.DonatedCountDict = donatedCountDict;
        ViewBag.AcceptedCountDict = acceptedCountDict;
        ViewBag.RegisteredCountDict = registeredCountDict;
        
        // Tính tổng số người đăng ký
        var totalBooked = await _context.KhungThoiGian.SumAsync(k => k.soNguoiDaDat ?? 0);
        var totalParticipants = Math.Max(totalBooked, await _context.LichSuHienMau.CountAsync());
        ViewBag.TotalParticipants = totalParticipants;

        // Lấy danh sách Top Donors (3-5 người hiến máu nhiều nhất)
        var topDonors = await _context.Donor
            .Include(d => d.User)
            .Include(d => d.LichSuHienMau)
            .Select(d => new TopDonorViewModel
            {
                MaNguoiHien = d.maNguoiHien,
                HoTen = d.User.hoTen,
                SoDienThoai = d.User.soDienThoai,
                SoLanHien = d.LichSuHienMau.Count()
            })
            .Where(d => d.SoLanHien > 0)
            .OrderByDescending(d => d.SoLanHien)
            .Take(5)
            .ToListAsync();

        // Gán thứ hạng cho mỗi donor
        for (int i = 0; i < topDonors.Count; i++)
        {
            topDonors[i].Rank = i + 1;
        }

        ViewBag.TopDonors = topDonors;

        // Tạo một Manager object với User info
        var manager = new Manager
        {
            maQuanTri = user.maNguoiDung,
            User = user
        };

        return View(manager);
    }

    // Lấy danh sách sự kiện (API)
    [HttpGet]
    public async Task<IActionResult> GetEvents()
    {
        try
        {
            var events = await _context.SuKienHienMau
                .OrderByDescending(e => e.thoiGianBatDau)
                .Select(e => new
                {
                    maSuKien = e.maSuKien,
                    tenSuKien = e.tenSuKien,
                    benhVienToChuc = e.benhVienToChuc,
                    thoiGianBatDau = e.thoiGianBatDau,
                    thoiGianKetThuc = e.thoiGianKetThuc,
                    trangThai = e.trangThai,
                    soNguoiDaDat = Math.Max(
                        _context.KhungThoiGian.Where(k => k.maSuKien == e.maSuKien).Sum(k => k.soNguoiDaDat ?? 0),
                        _context.LichSuHienMau.Count(l => l.maSuKien == e.maSuKien)
                    )
                })
                .ToListAsync();
            return Json(new { success = true, data = events });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    // Thêm sự kiện
    [HttpPost]
    public async Task<IActionResult> CreateEvent([FromBody] CreateEventRequest request)
    {
        try
        {
            if (string.IsNullOrEmpty(request.tenSuKien))
            {
                return Json(new { success = false, message = "Vui lòng nhập tên sự kiện" });
            }

            // Lấy danh sách ID để tìm mã sự kiện lớn nhất dựa trên giá trị SỐ thực tế
            var allEventIds = await _context.SuKienHienMau
                .Select(e => e.maSuKien)
                .ToListAsync();

            int nextNumber = 1;
            if (allEventIds.Any())
            {
                var maxNumber = allEventIds
                    .Where(id => !string.IsNullOrEmpty(id) && id.StartsWith("SK"))
                    .Select(id => int.TryParse(id.Substring(2), out int num) ? num : 0)
                    .DefaultIfEmpty(0)
                    .Max();
                
                nextNumber = maxNumber + 1;
            }

            var maSuKien = "SK" + nextNumber.ToString("D3");
            
            // Tự động xác định trạng thái
            var trangThai = DetermineEventStatus(request.thoiGianBatDau, request.thoiGianKetThuc);

            var suKien = new SuKienHienMau
            {
                maSuKien = maSuKien,
                tenSuKien = request.tenSuKien,
                benhVienToChuc = string.IsNullOrEmpty(request.benhVienToChuc) ? DEFAULT_HOSPITAL : request.benhVienToChuc,
                thoiGianBatDau = request.thoiGianBatDau,
                thoiGianKetThuc = request.thoiGianKetThuc,
                trangThai = trangThai
            };

            _context.SuKienHienMau.Add(suKien);
            await _context.SaveChangesAsync();

            // Xử lý thêm khum thời gian nếu có
            if (request.khungThoiGian != null && request.khungThoiGian.Count > 0)
            {
                int index = 0;
                foreach (var slot in request.khungThoiGian)
                {
                    var khungThoiGian = new KhungThoiGian
                    {
                        maKhungThoiGian = GenerateTimeSlotCode(maSuKien, index),
                        maSuKien = maSuKien,
                        thoiGianMo = slot.thoiGianMo,
                        thoiGianDong = slot.thoiGianDong,
                        soNguoiToiDa = slot.soNguoiToiDa,
                        soNguoiDaDat = 0
                    };
                    
                    _context.KhungThoiGian.Add(khungThoiGian);
                    index++;
                }
                
                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "Thêm sự kiện và khung thời gian thành công!", id = maSuKien });
            }

            return Json(new { success = true, message = "Thêm sự kiện thành công!", id = maSuKien });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = "Lỗi: " + ex.Message });
        }
    }

    // Lấy thông tin sự kiện để chỉnh sửa (kèm khung thời gian)
    [HttpGet]
    public async Task<IActionResult> GetEvent(string id)
    {
        try
        {
            var suKien = await _context.SuKienHienMau
                .Include(e => e.KhungThoiGian)
                .FirstOrDefaultAsync(e => e.maSuKien == id);
            if (suKien == null)
            {
                return Json(new { success = false, message = "Không tìm thấy sự kiện" });
            }

            var resultData = new
            {
                maSuKien = suKien.maSuKien,
                tenSuKien = suKien.tenSuKien,
                benhVienToChuc = suKien.benhVienToChuc,
                thoiGianBatDau = suKien.thoiGianBatDau,
                thoiGianKetThuc = suKien.thoiGianKetThuc,
                trangThai = suKien.trangThai,
                khungThoiGian = suKien.KhungThoiGian?.Select(k => new
                {
                    maKhungThoiGian = k.maKhungThoiGian,
                    thoiGianMo = k.thoiGianMo,
                    thoiGianDong = k.thoiGianDong,
                    soNguoiToiDa = k.soNguoiToiDa,
                    soNguoiDaDat = k.soNguoiDaDat
                }).ToList()
            };

            return Json(new { success = true, data = resultData });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    // Cập nhật sự kiện
    [HttpPost]
    public async Task<IActionResult> UpdateEvent([FromBody] UpdateEventRequest request)
    {
        try
        {
            var suKien = await _context.SuKienHienMau
                .Include(e => e.KhungThoiGian)
                .FirstOrDefaultAsync(e => e.maSuKien == request.maSuKien);
            if (suKien == null)
            {
                return Json(new { success = false, message = "Không tìm thấy sự kiện" });
            }

            suKien.tenSuKien = request.tenSuKien;
            suKien.benhVienToChuc = request.benhVienToChuc;
            suKien.thoiGianBatDau = request.thoiGianBatDau;
            suKien.thoiGianKetThuc = request.thoiGianKetThuc;
            suKien.trangThai = DetermineEventStatus(request.thoiGianBatDau, request.thoiGianKetThuc);

            _context.Update(suKien);
            await _context.SaveChangesAsync();

            // Xóa các khung thời gian cũ
            if (suKien.KhungThoiGian != null && suKien.KhungThoiGian.Count > 0)
            {
                _context.KhungThoiGian.RemoveRange(suKien.KhungThoiGian);
                await _context.SaveChangesAsync();
            }

            // Thêm các khung thời gian mới
            if (request.khungThoiGian != null && request.khungThoiGian.Count > 0)
            {
                int index = 0;
                foreach (var slot in request.khungThoiGian)
                {
                    var khungThoiGian = new KhungThoiGian
                    {
                        maKhungThoiGian = GenerateTimeSlotCode(request.maSuKien, index),
                        maSuKien = request.maSuKien,
                        thoiGianMo = slot.thoiGianMo,
                        thoiGianDong = slot.thoiGianDong,
                        soNguoiToiDa = slot.soNguoiToiDa,
                        soNguoiDaDat = 0
                    };
                    
                    _context.KhungThoiGian.Add(khungThoiGian);
                    index++;
                }
                
                await _context.SaveChangesAsync();
            }

            return Json(new { success = true, message = "Cập nhật sự kiện thành công!" });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = "Lỗi: " + ex.Message });
        }
    }

    // Xóa sự kiện
    [HttpPost]
    public async Task<IActionResult> DeleteEvent(string id)
    {
        try
        {
            var suKien = await _context.SuKienHienMau
                .Include(e => e.KhungThoiGian)
                .FirstOrDefaultAsync(e => e.maSuKien == id);
            if (suKien == null)
            {
                return Json(new { success = false, message = "Không tìm thấy sự kiện" });
            }

            // Xóa các khung thời gian liên quan
            if (suKien.KhungThoiGian != null)
            {
                _context.KhungThoiGian.RemoveRange(suKien.KhungThoiGian);
            }

            _context.SuKienHienMau.Remove(suKien);
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Xóa sự kiện thành công!" });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = "Lỗi: " + ex.Message });
        }
    }

    // Thêm khung thời gian cho sự kiện
    [HttpPost]
    public async Task<IActionResult> AddTimeSlot(string maSuKien, DateTime thoiGianMo, DateTime thoiGianDong, int soNguoiToiDa)
    {
        try
        {
            var suKien = await _context.SuKienHienMau.FirstOrDefaultAsync(e => e.maSuKien == maSuKien);
            if (suKien == null)
            {
                return Json(new { success = false, message = "Không tìm thấy sự kiện" });
            }

            // Lấy danh sách khung thời gian hiện có để tìm mã K lớn nhất
            var existingSlots = await _context.KhungThoiGian
                .Where(k => k.maSuKien == maSuKien)
                .Select(k => k.maKhungThoiGian)
                .ToListAsync();

            int nextSlotIndex = 0;
            if (existingSlots.Any())
            {
                nextSlotIndex = existingSlots
                    .Select(id => 
                    {
                        var parts = id?.Split("_K");
                        return parts != null && parts.Length == 2 && int.TryParse(parts[1], out int num) ? num : 0;
                    })
                    .DefaultIfEmpty(0)
                    .Max();
            }
            
            var maKhungThoiGian = GenerateTimeSlotCode(maSuKien, nextSlotIndex);
            
            var khungThoiGian = new KhungThoiGian
            {
                maKhungThoiGian = maKhungThoiGian,
                maSuKien = maSuKien,
                thoiGianMo = thoiGianMo,
                thoiGianDong = thoiGianDong,
                soNguoiToiDa = soNguoiToiDa,
                soNguoiDaDat = 0
            };

            _context.KhungThoiGian.Add(khungThoiGian);
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Thêm khung thời gian thành công!", data = khungThoiGian });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = "Lỗi: " + ex.Message });
        }
    }

    // Xóa khung thời gian
    [HttpPost]
    public async Task<IActionResult> DeleteTimeSlot(string maKhungThoiGian)
    {
        try
        {
            var khungThoiGian = await _context.KhungThoiGian.FirstOrDefaultAsync(k => k.maKhungThoiGian == maKhungThoiGian);
            if (khungThoiGian == null)
            {
                return Json(new { success = false, message = "Không tìm thấy khung thời gian" });
            }

            _context.KhungThoiGian.Remove(khungThoiGian);
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Xóa khung thời gian thành công!" });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = "Lỗi: " + ex.Message });
        }
    }

    // ===== QUẢN LÍ BÁC SĨ =====
    
    // Trang danh sách bác sĩ
    public async Task<IActionResult> Doctors()
    {
        string maNhanVien = HttpContext.Session.GetString("UserId");

        if (string.IsNullOrEmpty(maNhanVien))
        {
            return RedirectToAction("Login", "Account");
        }
        
        var user = await _context.User.FirstOrDefaultAsync(u => u.maNguoiDung == maNhanVien);

        if (user == null || user.vaiTro != 3)
        {
            return NotFound();
        }

        // Lấy danh sách bác sĩ (người dùng với vaiTro = 2)
        var doctors = await _context.User
            .Where(u => u.vaiTro == 2)
            .ToListAsync();

        // Tạo ViewModel để truyền dữ liệu
        var doctorList = new List<dynamic>();
        foreach (var doctor in doctors)
        {
            var medicalStaff = await _context.Medical_Staff.FirstOrDefaultAsync(m => m.maNhanVien == doctor.maNguoiDung);
            doctorList.Add(new
            {
                MaNhanVien = doctor.maNguoiDung,
                HoTen = doctor.hoTen,
                Email = doctor.tenDangNhap,
                SoDienThoai = doctor.soDienThoai,
                ChuyenKhoa = medicalStaff?.chuyenKhoa ?? "",
                DiaChi = doctor.diaChi,
                GioiTinh = doctor.gioiTinh ? "Nam" : "Nữ"
            });
        }

        return View(doctorList);
    }

    // API: Lấy danh sách bác sĩ
    [HttpGet]
    public async Task<IActionResult> GetDoctors()
    {
        try
        {
            var doctors = await _context.User
                .Where(u => u.vaiTro == 2)
                .ToListAsync();

            var doctorList = new List<object>();
            foreach (var doctor in doctors)
            {
                var medicalStaff = await _context.Medical_Staff.FirstOrDefaultAsync(m => m.maNhanVien == doctor.maNguoiDung);
                doctorList.Add(new
                {
                    maNhanVien = doctor.maNguoiDung,
                    hoTen = doctor.hoTen,
                    email = doctor.tenDangNhap,
                    soDienThoai = doctor.soDienThoai,
                    chuyenKhoa = medicalStaff?.chuyenKhoa ?? "",
                    diaChi = doctor.diaChi,
                    gioiTinh = doctor.gioiTinh ? "Nam" : "Nữ",
                    ngaySinh = doctor.ngaySinh.ToString("yyyy-MM-dd")
                });
            }

            return Json(new { success = true, data = doctorList });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    // API: Lấy danh sách chuyên môn
    [HttpGet]
    public IActionResult GetSpecializations()
    {
        try
        {
            var specializations = new List<string> { "Huyết học", "Truyền Máu" };
            return Json(new { success = true, data = specializations });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    // API: Lấy thông tin chi tiết bác sĩ để chỉnh sửa
    [HttpGet]
    public async Task<IActionResult> GetDoctor(string id)
    {
        try
        {
            var doctor = await _context.User.FirstOrDefaultAsync(u => u.maNguoiDung == id && u.vaiTro == 2);
            if (doctor == null)
            {
                return Json(new { success = false, message = "Không tìm thấy bác sĩ" });
            }

            var medicalStaff = await _context.Medical_Staff.FirstOrDefaultAsync(m => m.maNhanVien == id);

            var data = new
            {
                maNhanVien = doctor.maNguoiDung,
                hoTen = doctor.hoTen,
                email = doctor.tenDangNhap,
                soDienThoai = doctor.soDienThoai,
                chuyenKhoa = medicalStaff?.chuyenKhoa ?? "",
                diaChi = doctor.diaChi,
                gioiTinh = doctor.gioiTinh,
                ngaySinh = doctor.ngaySinh.ToString("yyyy-MM-dd"),
                cccd = doctor.cccd
            };

            return Json(new { success = true, data = data });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    // API: Thêm bác sĩ mới
    [HttpPost]
    public async Task<IActionResult> CreateDoctor([FromBody] CreateDoctorRequest request)
    {
        try
        {
            // Validate
            if (string.IsNullOrEmpty(request.hoTen) || string.IsNullOrEmpty(request.email))
            {
                return Json(new { success = false, message = "Vui lòng nhập tên và email" });
            }

            // Validate mật khẩu
            if (string.IsNullOrEmpty(request.matKhau) || request.matKhau.Length < 6 || !System.Text.RegularExpressions.Regex.IsMatch(request.matKhau, @"\d") || !System.Text.RegularExpressions.Regex.IsMatch(request.matKhau, @"[a-zA-Z]"))
            {
                return Json(new { success = false, message = "Mật khẩu phải có ít nhất 6 ký tự, chứa ít nhất 1 chữ số (0-9) và 1 chữ cái (a-z, A-Z)!" });
            }

            // Validate số điện thoại
            if (string.IsNullOrEmpty(request.soDienThoai) || request.soDienThoai.Length != 10 || !request.soDienThoai.StartsWith("0") || !request.soDienThoai.All(char.IsDigit))
            {
                return Json(new { success = false, message = "Số điện thoại phải bao gồm 10 chữ số và bắt đầu bằng số 0!" });
            }

            // Validate CCCD
            if (string.IsNullOrEmpty(request.cccd) || request.cccd.Length != 12 || !request.cccd.All(char.IsDigit))
            {
                return Json(new { success = false, message = "CCCD phải bao gồm đúng 12 chữ số!" });
            }

            // Kiểm tra trùng lặp
            var existingUser = await _context.User.FirstOrDefaultAsync(u => u.cccd == request.cccd || u.soDienThoai == request.soDienThoai || u.tenDangNhap == request.email);
            if (existingUser != null)
            {
                if (existingUser.cccd == request.cccd) return Json(new { success = false, message = "CCCD này đã được đăng ký cho người dùng khác!" });
                if (existingUser.soDienThoai == request.soDienThoai) return Json(new { success = false, message = "Số điện thoại này đã được đăng ký cho người dùng khác!" });
                if (existingUser.tenDangNhap == request.email) return Json(new { success = false, message = "Email này đã được đăng ký cho người dùng khác!" });
            }

            // Kiểm tra chuyên môn hợp lệ
            var validSpecializations = new[] { "Huyết học", "Truyền Máu" };
            if (!validSpecializations.Contains(request.chuyenKhoa))
            {
                return Json(new { success = false, message = "Chuyên môn không hợp lệ" });
            }

            // Sinh mã nhân viên
            var allDoctors = await _context.User.Where(u => u.vaiTro == 2).ToListAsync();
            int nextNumber = 1;
            if (allDoctors.Any())
            {
                var maxNumber = allDoctors
                    .Select(d => d.maNguoiDung)
                    .Where(id => !string.IsNullOrEmpty(id) && id.StartsWith("BS"))
                    .Select(id => int.TryParse(id.Substring(2), out int num) ? num : 0)
                    .DefaultIfEmpty(0)
                    .Max();
                
                nextNumber = maxNumber + 1;
            }

            var maNhanVien = "BS" + nextNumber.ToString("D3");

            // Tạo User
            var user = new User
            {
                maNguoiDung = maNhanVien,
                hoTen = request.hoTen,
                cccd = request.cccd,
                soDienThoai = request.soDienThoai,
                tenDangNhap = request.email,
                matKhau = request.matKhau,
                diaChi = request.diaChi,
                ngaySinh = request.ngaySinh,
                gioiTinh = request.gioiTinh,
                vaiTro = 2 // Bác sĩ
            };

            _context.User.Add(user);
            await _context.SaveChangesAsync();

            // Tạo Medical_Staff
            var medicalStaff = new Medical_Staff
            {
                maNhanVien = maNhanVien,
                chuyenKhoa = request.chuyenKhoa
            };

            _context.Medical_Staff.Add(medicalStaff);
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Thêm bác sĩ thành công!", id = maNhanVien });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = "Lỗi: " + ex.Message });
        }
    }

    // API: Cập nhật thông tin bác sĩ
    [HttpPost]
    public async Task<IActionResult> UpdateDoctor([FromBody] UpdateDoctorRequest request)
    {
        try
        {
            // Validate số điện thoại
            if (string.IsNullOrEmpty(request.soDienThoai) || request.soDienThoai.Length != 10 || !request.soDienThoai.StartsWith("0") || !request.soDienThoai.All(char.IsDigit))
            {
                return Json(new { success = false, message = "Số điện thoại phải bao gồm 10 chữ số và bắt đầu bằng số 0!" });
            }

            // Validate CCCD
            if (string.IsNullOrEmpty(request.cccd) || request.cccd.Length != 12 || !request.cccd.All(char.IsDigit))
            {
                return Json(new { success = false, message = "CCCD phải bao gồm đúng 12 chữ số!" });
            }

            // Kiểm tra trùng lặp (ngoại trừ chính bác sĩ này)
            var existingUser = await _context.User.FirstOrDefaultAsync(u => u.maNguoiDung != request.maNhanVien && (u.cccd == request.cccd || u.soDienThoai == request.soDienThoai));
            if (existingUser != null)
            {
                if (existingUser.cccd == request.cccd) return Json(new { success = false, message = "CCCD này đã được đăng ký cho người dùng khác!" });
                if (existingUser.soDienThoai == request.soDienThoai) return Json(new { success = false, message = "Số điện thoại này đã được đăng ký cho người dùng khác!" });
            }

            // Kiểm tra chuyên môn hợp lệ
            var validSpecializations = new[] { "Huyết học", "Truyền Máu" };
            if (!validSpecializations.Contains(request.chuyenKhoa))
            {
                return Json(new { success = false, message = "Chuyên môn không hợp lệ" });
            }

            var doctor = await _context.User.FirstOrDefaultAsync(u => u.maNguoiDung == request.maNhanVien && u.vaiTro == 2);
            if (doctor == null)
            {
                return Json(new { success = false, message = "Không tìm thấy bác sĩ" });
            }

            // Cập nhật User
            doctor.hoTen = request.hoTen;
            doctor.cccd = request.cccd;
            doctor.soDienThoai = request.soDienThoai;
            doctor.diaChi = request.diaChi;
            doctor.ngaySinh = request.ngaySinh;
            doctor.gioiTinh = request.gioiTinh;

            // Xử lý đổi mật khẩu nếu người dùng có nhập vào
            if (!string.IsNullOrEmpty(request.matKhauMoi))
            {
                if (string.IsNullOrEmpty(request.matKhauCu))
                {
                    return Json(new { success = false, message = "Vui lòng nhập mật khẩu hiện tại để đổi mật khẩu!" });
                }
                
                if (doctor.matKhau != request.matKhauCu)
                {
                    return Json(new { success = false, message = "Mật khẩu hiện tại không chính xác!" });
                }

                if (request.matKhauMoi.Length < 6 || !System.Text.RegularExpressions.Regex.IsMatch(request.matKhauMoi, @"\d") || !System.Text.RegularExpressions.Regex.IsMatch(request.matKhauMoi, @"[a-zA-Z]"))
                {
                    return Json(new { success = false, message = "Mật khẩu mới phải có ít nhất 6 ký tự, chứa ít nhất 1 chữ số (0-9) và 1 chữ cái (a-z, A-Z)!" });
                }

                doctor.matKhau = request.matKhauMoi;
            }

            _context.Update(doctor);
            await _context.SaveChangesAsync();

            // Cập nhật Medical_Staff
            var medicalStaff = await _context.Medical_Staff.FirstOrDefaultAsync(m => m.maNhanVien == request.maNhanVien);
            if (medicalStaff != null)
            {
                medicalStaff.chuyenKhoa = request.chuyenKhoa;
                _context.Update(medicalStaff);
                await _context.SaveChangesAsync();
            }

            return Json(new { success = true, message = "Cập nhật bác sĩ thành công!" });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = "Lỗi: " + ex.Message });
        }
    }

    // API: Xóa bác sĩ
    [HttpPost]
    public async Task<IActionResult> DeleteDoctor(string id)
    {
        try
        {
            var doctor = await _context.User.FirstOrDefaultAsync(u => u.maNguoiDung == id && u.vaiTro == 2);
            if (doctor == null)
            {
                return Json(new { success = false, message = "Không tìm thấy bác sĩ" });
            }

            // Xóa Medical_Staff
            var medicalStaff = await _context.Medical_Staff.FirstOrDefaultAsync(m => m.maNhanVien == id);
            if (medicalStaff != null)
            {
                _context.Medical_Staff.Remove(medicalStaff);
            }

            // Xóa User
            _context.User.Remove(doctor);
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Xóa bác sĩ thành công!" });
        }
        catch (Exception ex)
        {
            var errorMessage = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
            return Json(new { success = false, message = "Chi tiết lỗi CSDL: " + errorMessage });
        }
    }

    // ===== QUẢN LÝ NGƯỜI HIẾN MÁU =====
    public async Task<IActionResult> Donors()
    {
        string maNhanVien = HttpContext.Session.GetString("UserId");

        if (string.IsNullOrEmpty(maNhanVien))
        {
            return RedirectToAction("Login", "Account");
        }
        
        var user = await _context.User.FirstOrDefaultAsync(u => u.maNguoiDung == maNhanVien);

        if (user == null || user.vaiTro != 3)
        {
            return NotFound();
        }

        return View();
    }

    [HttpGet]
    public async Task<IActionResult> GetDonorsList()
    {
        try
        {
            var donors = await _context.Donor
                .Include(d => d.User)
                .Include(d => d.LichSuHienMau)
                .ToListAsync();

            var donorList = donors.Select(d => new
            {
                maNguoiHien = d.maNguoiHien,
                hoTen = d.User?.hoTen ?? "Chưa cập nhật",
                email = d.User?.tenDangNhap ?? "Chưa cập nhật",
                soDienThoai = d.User?.soDienThoai ?? "Chưa cập nhật",
                diaChi = d.User?.diaChi ?? "Chưa cập nhật",
                gioiTinh = d.User != null ? (d.User.gioiTinh ? "Nam" : "Nữ") : "Chưa cập nhật",
                nhomMau = string.IsNullOrEmpty(d.nhomMau) ? "Chưa xác định" : d.nhomMau,
                soLanHien = d.LichSuHienMau?.Count() ?? 0,
                lanHienCuoi = d.LichSuHienMau?.OrderByDescending(x => x.ngayHien).FirstOrDefault()?.ngayHien?.ToString("dd/MM/yyyy") ?? "Chưa có dữ liệu"
            }).ToList();

            return Json(new { success = true, data = donorList });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    // API: Xóa người hiến máu
    [HttpPost]
    public async Task<IActionResult> DeleteDonor(string id)
    {
        try
        {
            var donor = await _context.Donor
                .Include(d => d.LichSuHienMau)
                .Include(d => d.ToKhaiSucKhoe)
                .FirstOrDefaultAsync(d => d.maNguoiHien == id);
            
            if (donor == null)
            {
                return Json(new { success = false, message = "Không tìm thấy người hiến máu" });
            }

            // Xóa toàn bộ lịch hẹn / tờ khai sức khỏe
            if (donor.ToKhaiSucKhoe != null && donor.ToKhaiSucKhoe.Any())
            {
                foreach (var toKhai in donor.ToKhaiSucKhoe)
                {
                    if (!string.IsNullOrEmpty(toKhai.maKhungThoiGian))
                    {
                        var khungThoiGian = await _context.KhungThoiGian.FirstOrDefaultAsync(k => k.maKhungThoiGian == toKhai.maKhungThoiGian);
                        if (khungThoiGian != null && khungThoiGian.soNguoiDaDat > 0)
                        {
                            khungThoiGian.soNguoiDaDat--;
                            _context.KhungThoiGian.Update(khungThoiGian);
                        }
                    }
                }
                _context.ToKhaiSucKhoe.RemoveRange(donor.ToKhaiSucKhoe);
            }

            // Xóa toàn bộ lịch sử hiến máu liên quan
            if (donor.LichSuHienMau != null && donor.LichSuHienMau.Any())
            {
                _context.LichSuHienMau.RemoveRange(donor.LichSuHienMau);
            }

            // Xóa thực thể Donor
            _context.Donor.Remove(donor);

            // Xóa tài khoản User liên kết
            var user = await _context.User.FirstOrDefaultAsync(u => u.maNguoiDung == id);
            if (user != null)
            {
                _context.User.Remove(user);
            }

            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Đã xóa người hiến máu và toàn bộ dữ liệu liên quan!" });
        }
        catch (Exception ex)
        {
            var errorMessage = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
            return Json(new { success = false, message = "Chi tiết lỗi CSDL: " + errorMessage });
        }
    }

    // ===== BÁO CÁO THỐNG KÊ =====
    public async Task<IActionResult> Report()
    {
        string maNhanVien = HttpContext.Session.GetString("UserId");

        if (string.IsNullOrEmpty(maNhanVien))
        {
            return RedirectToAction("Login", "Account");
        }
        
        var user = await _context.User.FirstOrDefaultAsync(u => u.maNguoiDung == maNhanVien);

        if (user == null || user.vaiTro != 3)
        {
            return NotFound();
        }

        var now = DateTime.Now;
        var reportEvents = await _context.SuKienHienMau
            .Where(e => e.thoiGianBatDau != null)
            .OrderByDescending(e => e.thoiGianBatDau)
            .ToListAsync();

        foreach (var evt in reportEvents)
        {
            if (evt.thoiGianBatDau.HasValue && evt.thoiGianKetThuc.HasValue)
            {
                var endOfDay = evt.thoiGianKetThuc.Value.Date.AddDays(1).AddTicks(-1);
                if (now < evt.thoiGianBatDau.Value)
                {
                    evt.trangThai = "Sắp diễn ra";
                }
                else if (now >= evt.thoiGianBatDau.Value && now <= endOfDay)
                {
                    evt.trangThai = "Đang diễn ra";
                }
                else
                {
                    evt.trangThai = "Đã kết thúc";
                }
            }
            else if (evt.thoiGianBatDau.HasValue)
            {
                evt.trangThai = now < evt.thoiGianBatDau.Value ? "Sắp diễn ra" : "Đang diễn ra";
            }
        }

        ViewBag.CompletedEvents = reportEvents;
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> GetEventReport(string maSuKien)
    {
        try
        {
            var suKien = await _context.SuKienHienMau.FirstOrDefaultAsync(e => e.maSuKien == maSuKien);
            if (suKien == null) return Json(new { success = false, message = "Không tìm thấy sự kiện" });

            var lichSuList = await _context.LichSuHienMau
                .Include(l => l.Donor).ThenInclude(d => d.User)
                .Where(l => l.maSuKien == maSuKien)
                .ToListAsync();

            var registrations = await _context.ToKhaiSucKhoe
                .Include(t => t.Donor).ThenInclude(d => d.User)
                .Include(t => t.KhungThoiGian)
                .Include(t => t.LichHien)
                .Where(t => t.KhungThoiGian != null && t.KhungThoiGian.maSuKien == maSuKien)
                .ToListAsync();

            var mappedLichSu = lichSuList.Select(l => {
                string rawBg = string.IsNullOrEmpty(l.Donor?.nhomMau) ? "" : l.Donor.nhomMau.Trim().ToUpper();
                string mappedBg = "Chưa xác định";
                if (rawBg.StartsWith("AB")) mappedBg = "AB";
                else if (rawBg.StartsWith("A")) mappedBg = "A";
                else if (rawBg.StartsWith("B")) mappedBg = "B";
                else if (rawBg.StartsWith("O")) mappedBg = "O";

                return new {
                    Original = l,
                    MappedBg = mappedBg,
                    LuongMau = l.luongMauHien ?? 0
                };
            }).ToList();

            var bloodGroups = new List<object>();
            foreach (var bg in new[] { "O", "A", "B", "AB" })
            {
                bloodGroups.Add(new {
                    nhomMau = bg,
                    soLuong = mappedLichSu.Count(x => x.MappedBg == bg),
                    luongMau = mappedLichSu.Where(x => x.MappedBg == bg).Sum(x => x.LuongMau)
                });
            }

            var chuaXacDinhCount = mappedLichSu.Count(x => x.MappedBg == "Chưa xác định");
            if (chuaXacDinhCount > 0)
            {
                bloodGroups.Add(new {
                    nhomMau = "Chưa xác định",
                    soLuong = chuaXacDinhCount,
                    luongMau = mappedLichSu.Where(x => x.MappedBg == "Chưa xác định").Sum(x => x.LuongMau)
                });
            }

            var donors = mappedLichSu.Select(x => new {
                hoTen = x.Original.Donor?.User?.hoTen ?? "Không rõ",
                soDienThoai = x.Original.Donor?.User?.soDienThoai ?? "",
                nhomMau = string.IsNullOrEmpty(x.Original.Donor?.nhomMau) ? "Chưa xác định" : x.Original.Donor.nhomMau,
                luongMau = x.LuongMau,
                ngayHien = x.Original.ngayHien?.ToString("dd/MM/yyyy") ?? "",
                ghiChu = x.Original.ghichu ?? ""
            }).ToList();

            var registrationList = registrations.Select(t => new {
                hoTen = t.Donor?.User?.hoTen ?? "Không rõ",
                soDienThoai = t.Donor?.User?.soDienThoai ?? "",
                khungGio = t.KhungThoiGian != null && t.KhungThoiGian.thoiGianMo.HasValue && t.KhungThoiGian.thoiGianDong.HasValue ? $"{t.KhungThoiGian.thoiGianMo.Value:HH:mm} - {t.KhungThoiGian.thoiGianDong.Value:HH:mm}<br/>{t.KhungThoiGian.thoiGianMo.Value:dd/MM/yyyy}" : (t.KhungThoiGian?.maKhungThoiGian ?? "Chưa rõ"),
                trangThai = t.LichHien != null && t.LichHien.trangThai != 0 ? "Đã hiến" : "Đã đăng ký",
                ngayDangKy = t.ngayKhai?.ToString("dd/MM/yyyy") ?? "",
                luongMau = lichSuList.FirstOrDefault(l => l.maNguoiHien == t.maNguoiHien)?.luongMauHien ?? 0
            }).ToList();

            return Json(new { success = true, eventInfo = new { tenSuKien = suKien.tenSuKien, thoiGian = $"{suKien.thoiGianBatDau?.ToString("dd/MM/yyyy")} - {suKien.thoiGianKetThuc?.ToString("dd/MM/yyyy")}", diaDiem = suKien.benhVienToChuc }, tongNguoiDangKy = registrationList.Count, tongNguoiHien = lichSuList.Count, tongLuongMau = lichSuList.Sum(l => l.luongMauHien ?? 0), bloodGroups = bloodGroups, registrations = registrationList, donors = donors });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    // Hồ sơ cá nhân Manager
    public async Task<IActionResult> Profile()
    {
        string maNhanVien = HttpContext.Session.GetString("UserId");

        if (string.IsNullOrEmpty(maNhanVien))
        {
            return RedirectToAction("Login", "Account");
        }
        
        var user = await _context.User.FirstOrDefaultAsync(u => u.maNguoiDung == maNhanVien);

        if (user == null || user.vaiTro != 3)
        {
            return NotFound();
        }

        // Tạo một Manager object với User info
        var manager = new Manager
        {
            maQuanTri = user.maNguoiDung,
            User = user
        };

        return View(manager);
    }

    // Cập nhật hồ sơ cá nhân
    [HttpPost]
    public async Task<IActionResult> UpdateProfile(string hoTen, string email, string cccd, DateTime ngaySinh, bool gioiTinh, string soDienThoai, string diaChi, string? matKhauHienTai, string? matKhauMoi)
    {
        string maNhanVien = HttpContext.Session.GetString("UserId");

        if (string.IsNullOrEmpty(maNhanVien))
        {
            return RedirectToAction("Login", "Account");
        }
        
        var user = await _context.User.FirstOrDefaultAsync(u => u.maNguoiDung == maNhanVien);

        if (user != null && user.vaiTro == 3)
        {
            // Kiểm tra và cập nhật email
            if (!string.IsNullOrEmpty(email) && email != user.tenDangNhap)
            {
                if (!email.EndsWith("@gmail.com"))
                {
                    TempData["ErrorMessage"] = "Email phải có định dạng @gmail.com!";
                    return RedirectToAction("Profile");
                }

                var emailExists = await _context.User.AnyAsync(u => u.tenDangNhap == email && u.maNguoiDung != user.maNguoiDung);
                if (emailExists)
                {
                    TempData["ErrorMessage"] = "Email này đã được sử dụng bởi tài khoản khác!";
                    return RedirectToAction("Profile");
                }
                user.tenDangNhap = email;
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

                if (user.matKhau != matKhauHienTai)
                {
                    TempData["ErrorMessage"] = "Mật khẩu hiện tại không chính xác!";
                    return RedirectToAction("Profile");
                }

                if (matKhauMoi.Length < 6 || !System.Text.RegularExpressions.Regex.IsMatch(matKhauMoi, @"\d") || !System.Text.RegularExpressions.Regex.IsMatch(matKhauMoi, @"[a-zA-Z]"))
                {
                    TempData["ErrorMessage"] = "Mật khẩu mới phải có ít nhất 6 ký tự, chứa ít nhất 1 chữ số (0-9) và 1 chữ cái (a-z, A-Z)!";
                    return RedirectToAction("Profile");
                }

                user.matKhau = matKhauMoi;
            }

            user.hoTen = hoTen;
            user.cccd = cccd;
            user.ngaySinh = ngaySinh;
            user.gioiTinh = gioiTinh;
            user.soDienThoai = soDienThoai;
            user.diaChi = diaChi;

            _context.Update(user);
            await _context.SaveChangesAsync();
            
            TempData["SuccessMessage"] = "Cập nhật hồ sơ thành công!";
        }

        return RedirectToAction("Profile");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

// DTOs for Event Management
public class TimeSlotInput
{
    public DateTime thoiGianMo { get; set; }
    public DateTime thoiGianDong { get; set; }
    public int soNguoiToiDa { get; set; }
}

public class CreateEventRequest
{
    public string? tenSuKien { get; set; }
    public string? benhVienToChuc { get; set; }
    public DateTime thoiGianBatDau { get; set; }
    public DateTime thoiGianKetThuc { get; set; }
    public List<TimeSlotInput>? khungThoiGian { get; set; }
}

public class UpdateEventRequest
{
    public string? maSuKien { get; set; }
    public string? tenSuKien { get; set; }
    public string? benhVienToChuc { get; set; }
    public DateTime thoiGianBatDau { get; set; }
    public DateTime thoiGianKetThuc { get; set; }
    public List<TimeSlotInput>? khungThoiGian { get; set; }
}

// Doctor Management DTOs
public class CreateDoctorRequest
{
    public string? hoTen { get; set; }
    public string? cccd { get; set; }
    public string? soDienThoai { get; set; }
    public string? email { get; set; }
    public string? matKhau { get; set; }
    public string? chuyenKhoa { get; set; }
    public string? diaChi { get; set; }
    public DateTime ngaySinh { get; set; }
    public bool gioiTinh { get; set; }
}

public class UpdateDoctorRequest
{
    public string? maNhanVien { get; set; }
    public string? hoTen { get; set; }
    public string? cccd { get; set; }
    public string? soDienThoai { get; set; }
    public string? chuyenKhoa { get; set; }
    public string? diaChi { get; set; }
    public DateTime ngaySinh { get; set; }
    public bool gioiTinh { get; set; }
    public string? matKhauCu { get; set; }
    public string? matKhauMoi { get; set; }
}
