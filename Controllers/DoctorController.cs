using Microsoft.AspNetCore.Mvc;
using QuanLyHienMau.Data;
using QuanLyHienMau.Models;
using QuanLyHienMau.Models.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;

namespace QuanLyHienMau.Controllers
{
    public class DoctorController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DoctorController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var now = DateTime.Now;
            var events = await _context.SuKienHienMau
                .Include(e => e.KhungThoiGian)
                .Where(e => e.thoiGianBatDau <= now && e.thoiGianKetThuc >= now)
                .OrderBy(e => e.thoiGianBatDau)
                .ToListAsync();

            // Lấy danh sách Tờ khai để đếm số lượng người đăng ký thực tế
            var toKhais = await _context.ToKhaiSucKhoe
                .Include(t => t.LichHien)
                .Include(t => t.KhungThoiGian)
                .Where(t => t.LichHien != null)
                .ToListAsync();

            var viewModel = new DoctorDashboardViewModel
            {
                UpcomingEvents = events.Select(e => new Models.EventViewModel
                {
                    Event = e,
                    Registrations = Math.Max(e.KhungThoiGian?.Sum(k => k.soNguoiDaDat ?? 0) ?? 0, toKhais.Count(t => t.KhungThoiGian?.maSuKien == e.maSuKien)),
                    Accepted = toKhais.Count(t => t.KhungThoiGian?.maSuKien == e.maSuKien && t.LichHien != null && t.LichHien.trangThai != 0),
                    Status = DetermineEventStatus(e.thoiGianBatDau, e.thoiGianKetThuc)
                })
                .ToList()
            };

            return View(viewModel);
        }

        // Hồ sơ cá nhân Doctor
        public async Task<IActionResult> Profile()
        {
            string maNhanVien = HttpContext.Session.GetString("UserId");

            if (string.IsNullOrEmpty(maNhanVien))
            {
                return RedirectToAction("Login", "Account");
            }
            
            var medicalStaff = await _context.Medical_Staff
                .Include(m => m.User)
                .FirstOrDefaultAsync(m => m.maNhanVien == maNhanVien);

            if (medicalStaff == null)
            {
                // Fallback nếu không có medicalStaff nhưng có User
                var user = await _context.User.FirstOrDefaultAsync(u => u.maNguoiDung == maNhanVien);
                if (user == null || user.vaiTro != 2) return NotFound();
                medicalStaff = new Medical_Staff { maNhanVien = user.maNguoiDung, User = user };
            }

            return View(medicalStaff);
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

            if (user != null && user.vaiTro == 2)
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

                // Kiểm tra và xử lý đổi mật khẩu
                if (!string.IsNullOrEmpty(matKhauHienTai) || !string.IsNullOrEmpty(matKhauMoi))
                {
                    if (string.IsNullOrEmpty(matKhauHienTai) || string.IsNullOrEmpty(matKhauMoi)) return RedirectToAction("Profile");
                    if (user.matKhau != matKhauHienTai)
                    {
                        TempData["ErrorMessage"] = "Mật khẩu hiện tại không chính xác!";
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

        private string DetermineEventStatus(DateTime? thoiGianBatDau, DateTime? thoiGianKetThuc)
        {
            var now = System.DateTime.Now;
            if (!thoiGianBatDau.HasValue || !thoiGianKetThuc.HasValue) return "Không xác định";
            var endOfDay = thoiGianKetThuc.Value.Date.AddDays(1).AddTicks(-1);
            if (now < thoiGianBatDau) return "Sắp diễn ra";
            if (now >= thoiGianBatDau && now <= endOfDay) return "Đang diễn ra";
            return "Đã kết thúc";
        }

        [HttpGet]
        public async Task<IActionResult> GetNextMaTuiMau()
        {
            try
            {
                var allTuiMauIds = await _context.Set<DonViMau>().Select(d => d.matui).ToListAsync();
                int nextId = 1;
                if (allTuiMauIds.Any())
                {
                    nextId = allTuiMauIds
                        .Where(id => !string.IsNullOrEmpty(id) && id.StartsWith("MT"))
                        .Select(id => int.TryParse(id.Substring(2), out int num) ? num : 0)
                        .DefaultIfEmpty(0)
                        .Max() + 1;
                }
                string nextMaTuiMau = "MT" + nextId.ToString("D3");
                return Json(new { success = true, nextMaTuiMau = nextMaTuiMau });
            }
            catch (Exception ex)
            {
                var innerMsg = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                return Json(new { success = false, message = "Lỗi hệ thống: " + innerMsg });
            }
        }

        [HttpGet]
        public async Task<IActionResult> EventDetails(string id)
        {
            string maNhanVien = HttpContext.Session.GetString("UserId");
            if (!string.IsNullOrEmpty(maNhanVien))
            {
                var user = await _context.User.FirstOrDefaultAsync(u => u.maNguoiDung == maNhanVien);
                ViewBag.DoctorName = user?.hoTen ?? user?.tenDangNhap;
            }

            var suKien = await _context.SuKienHienMau.FirstOrDefaultAsync(s => s.maSuKien == id);
            if (suKien == null) return NotFound();

            // Lấy thông tin Tờ khai dựa trên mã sự kiện và join với LichHien (thông qua maToKhai)
            var toKhais = await _context.ToKhaiSucKhoe
                .Include(t => t.Donor)
                    .ThenInclude(d => d.User)
                .Include(t => t.Donor)
                    .ThenInclude(d => d.LichSuHienMau)
                .Include(t => t.KhungThoiGian)
                .Include(t => t.LichHien)
                .Where(t => t.KhungThoiGian != null && t.KhungThoiGian.maSuKien == id && t.LichHien != null)
                .ToListAsync();

            // Logic thống kê: Tổng đăng ký (bao gồm cả -1), Đang chờ (trạng thái = 0) và Đã tiếp nhận (trạng thái != 0)
            int totalRegistered = toKhais.Count;
            int waiting = toKhais.Count(t => t.LichHien.trangThai == 0);
            int received = toKhais.Count(t => t.LichHien.trangThai != 0); 

            ViewBag.Event = suKien;
            ViewBag.TotalRegistered = totalRegistered;
            ViewBag.Waiting = waiting;
            ViewBag.Received = received;

            return View(toKhais);
        }

        [HttpPost]
        public async Task<IActionResult> ConfirmReception(string maLichHien)
        {
            var lichHien = await _context.Set<LichHien>().FirstOrDefaultAsync(l => l.maLichHien == maLichHien);
            if (lichHien == null) return Json(new { success = false, message = "Không tìm thấy lịch hẹn" });

            // Cập nhật trạng thái thành 1 (Đã tiếp nhận)
            lichHien.trangThai = 1;
            _context.Update(lichHien);
            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> SubmitScreening([FromBody] ScreeningRequest request)
        {
            try
            {
                var lichHien = await _context.Set<LichHien>()
                    .Include(l => l.ToKhaiSucKhoe)
                        .ThenInclude(t => t.KhungThoiGian)
                    .FirstOrDefaultAsync(l => l.maLichHien == request.maLichHien);

                if (lichHien == null)
                    return Json(new { success = false, message = "Không tìm thấy lịch hẹn trùng khớp!" });

                var donor = await _context.Donor.FirstOrDefaultAsync(d => d.maNguoiHien == lichHien.ToKhaiSucKhoe.maNguoiHien);

                // 1. Tự động sinh mã PhieuSangLoc (Ví dụ: P001, P002)
                var allPhieuIds = await _context.Set<PhieuSangLoc>().Select(p => p.maphieu).ToListAsync();
                int nextPhieuId = 1;
                if (allPhieuIds.Any())
                {
                    nextPhieuId = allPhieuIds
                        .Select(id => System.Text.RegularExpressions.Regex.Match(id ?? "", @"\d+").Success ? int.Parse(System.Text.RegularExpressions.Regex.Match(id ?? "", @"\d+").Value) : 0)
                        .DefaultIfEmpty(0)
                        .Max() + 1;
                }
                string maPhieu = "P" + nextPhieuId.ToString("D3");

                // 2. Tạo bản ghi Phiếu Sàng Lọc
                var phieu = new PhieuSangLoc
                {
                    maphieu = maPhieu,
                    malichhien = request.maLichHien,
                    chisoBMI = request.chisoBMI,
                    huyetap = request.huyetAp,
                    mach = request.mach,
                    nhietdo = request.nhietDo,
                    cau1 = request.cau1,
                    cau2 = request.cau2,
                    cau3 = request.cau3,
                    cau4 = request.cau4,
                    ketluan = request.ketLuan,
                    lydo = request.lyDo
                };
                _context.Set<PhieuSangLoc>().Add(phieu);

                // 3. Cập nhật thông tin Cân nặng, Chiều cao, Nhóm máu lại cho Donor
                if (donor != null)
                {
                    if (request.canNang.HasValue) donor.CanNang = request.canNang;
                    if (request.chieuCao.HasValue) donor.chieuCao = request.chieuCao;
                    if (!string.IsNullOrEmpty(request.nhomMau)) donor.nhomMau = request.nhomMau;
                    _context.Donor.Update(donor);
                }

                // 4. Xử lý logic nếu đánh giá KHÔNG ĐẠT (ketLuan == 0)
                if (request.ketLuan == 0)
                {
                    // Cập nhật trạng thái lịch hiến thành -1 (Không đạt/Hủy)
                    lichHien.trangThai = -1; 

                    // Trả lại chỗ trống cho sự kiện để người khác có thể đăng ký thay thế
                    if (lichHien.ToKhaiSucKhoe != null && !string.IsNullOrEmpty(lichHien.ToKhaiSucKhoe.maKhungThoiGian))
                    {
                        var khungThoiGian = await _context.KhungThoiGian.FirstOrDefaultAsync(k => k.maKhungThoiGian == lichHien.ToKhaiSucKhoe.maKhungThoiGian);
                        if (khungThoiGian != null && khungThoiGian.soNguoiDaDat > 0)
                        {
                            khungThoiGian.soNguoiDaDat--;
                            _context.KhungThoiGian.Update(khungThoiGian);
                        }
                    }

                    // Sinh mã Lịch sử hiến máu mới
                    var allLichSuIds = await _context.LichSuHienMau.Select(l => l.maLichSu).ToListAsync();
                    int nextLichSuId = 1;
                    if (allLichSuIds.Any())
                    {
                        nextLichSuId = allLichSuIds
                            .Select(id => System.Text.RegularExpressions.Regex.Match(id ?? "", @"\d+").Success ? int.Parse(System.Text.RegularExpressions.Regex.Match(id ?? "", @"\d+").Value) : 0)
                            .DefaultIfEmpty(0)
                            .Max() + 1;
                    }
                    string maLichSu = "LS" + nextLichSuId.ToString("D3");

                    // Tạo bản ghi Lịch sử nhưng KHÔNG có lượng máu, trạng thái = 0 (Không đủ điều kiện)
                    var lichSu = new LichSuHienMau
                    {
                        maLichSu = maLichSu,
                        maNguoiHien = lichHien.ToKhaiSucKhoe.maNguoiHien,
                        maSuKien = lichHien.ToKhaiSucKhoe.KhungThoiGian?.maSuKien,
                        ngayHien = DateTime.Now,
                        luongMauHien = 0, // KHÔNG LẤY MÁU (Gán 0 để đề phòng DB không cho phép NULL)
                        trangthai = 0,       // KHÔNG ĐẠT YÊU CẦU
                        ghichu = "Không đủ yêu cầu: " + request.lyDo
                    };
                    _context.LichSuHienMau.Add(lichSu);
                }
                else
                {
                    // Nếu ĐẠT, trạng thái lịch hiến chuyển sang bước Lấy máu (trạng thái 2)
                    lichHien.trangThai = 2; 
                }

                _context.Set<LichHien>().Update(lichHien);
                await _context.SaveChangesAsync();

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                var innerMsg = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                return Json(new { success = false, message = "Lỗi hệ thống: " + innerMsg });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SubmitBloodCollection([FromBody] BloodCollectionRequest request)
        {
            try
            {
                var lichHien = await _context.Set<LichHien>()
                    .Include(l => l.ToKhaiSucKhoe)
                        .ThenInclude(t => t.KhungThoiGian)
                    .FirstOrDefaultAsync(l => l.maLichHien == request.maLichHien);

                if (lichHien == null)
                    return Json(new { success = false, message = "Không tìm thấy lịch hẹn trùng khớp!" });

                // Cập nhật trạng thái lịch hiến tùy theo kết quả
                if (request.trangThai == 1) // Lấy máu thành công
                {
                    lichHien.trangThai = 5; // 5 = Đánh dấu đã hoàn tất toàn bộ quy trình
                }
                else // Có sự cố
                {
                    lichHien.trangThai = -1;
                    
                    // Trả lại chỗ trống cho sự kiện (KHÔNG xóa vật lý để tránh lỗi khóa ngoại DB)
                    if (lichHien.ToKhaiSucKhoe != null)
                    {
                        if (!string.IsNullOrEmpty(lichHien.ToKhaiSucKhoe.maKhungThoiGian))
                        {
                            var khungThoiGian = await _context.KhungThoiGian.FirstOrDefaultAsync(k => k.maKhungThoiGian == lichHien.ToKhaiSucKhoe.maKhungThoiGian);
                            if (khungThoiGian != null && khungThoiGian.soNguoiDaDat > 0)
                            {
                                khungThoiGian.soNguoiDaDat--;
                                _context.KhungThoiGian.Update(khungThoiGian);
                            }
                        }
                    }
                }
                _context.Update(lichHien);

                // Tìm phiếu sàng lọc tương ứng với lịch hẹn để lấy maphieu
                var phieu = await _context.Set<PhieuSangLoc>().FirstOrDefaultAsync(p => p.malichhien == request.maLichHien);
                if (phieu == null)
                    return Json(new { success = false, message = "Không tìm thấy phiếu sàng lọc cho người hiến máu này!" });

                // 1. Lưu thông tin Đơn vị máu (Túi máu) và lưu lý do khi có sự cố (trạng thái = 0)
                var donViMau = new DonViMau
                {
                    matui = request.maTuiMau,
                    maphieu = phieu.maphieu,
                    thetich = request.trangThai == 1 ? request.theTich : 0, // Về 0 nếu có sự cố
                    thoiDiemLay = DateTime.Now,
                    thoiLuong = request.thoiGianLay,
                    trangthai = request.trangThai,
                    lydo = request.trangThai == 0 ? request.lyDo : null // <--- Chỉ lưu lý do khi trạng thái = 0
                };
                _context.Set<DonViMau>().Add(donViMau);

                // 2. Cập nhật hoặc Tạo bản ghi Lịch sử hiến máu trùng với sự kiện
                var existingLichSu = await _context.LichSuHienMau
                    .FirstOrDefaultAsync(l => l.maNguoiHien == lichHien.ToKhaiSucKhoe.maNguoiHien 
                                           && l.maSuKien == lichHien.ToKhaiSucKhoe.KhungThoiGian.maSuKien);

                if (existingLichSu != null)
                {
                    existingLichSu.luongMauHien = request.trangThai == 1 ? request.theTich : 0;
                    existingLichSu.trangthai = request.trangThai;
                    existingLichSu.ghichu = request.lyDo;
                    existingLichSu.ngayHien = DateTime.Now;
                    _context.LichSuHienMau.Update(existingLichSu);
                }
                else
                {
                    var allLichSuIds = await _context.LichSuHienMau.Select(l => l.maLichSu).ToListAsync();
                    int nextLichSuId = 1;
                    if (allLichSuIds.Any())
                    {
                        nextLichSuId = allLichSuIds
                            .Select(id => System.Text.RegularExpressions.Regex.Match(id ?? "", @"\d+").Success ? int.Parse(System.Text.RegularExpressions.Regex.Match(id ?? "", @"\d+").Value) : 0)
                            .DefaultIfEmpty(0)
                            .Max() + 1;
                    }
                    string maLichSu = "LS" + nextLichSuId.ToString("D3");

                    var lichSu = new LichSuHienMau
                    {
                        maLichSu = maLichSu,
                        maNguoiHien = lichHien.ToKhaiSucKhoe.maNguoiHien,
                        maSuKien = lichHien.ToKhaiSucKhoe.KhungThoiGian?.maSuKien,
                        ngayHien = DateTime.Now,
                        luongMauHien = request.trangThai == 1 ? request.theTich : 0, 
                        trangthai = request.trangThai,
                        ghichu = request.lyDo
                    };
                    _context.LichSuHienMau.Add(lichSu);
                }

                await _context.SaveChangesAsync();

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                var innerMsg = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                return Json(new { success = false, message = "Lỗi hệ thống: " + innerMsg });
            }
        }

        // ===== BÁO CÁO THỐNG KÊ CHO BÁC SĨ =====
        public async Task<IActionResult> Report()
        {
            string maNhanVien = HttpContext.Session.GetString("UserId");

            if (string.IsNullOrEmpty(maNhanVien))
            {
                return RedirectToAction("Login", "Account");
            }

            var user = await _context.User.FirstOrDefaultAsync(u => u.maNguoiDung == maNhanVien);
            if (user == null || user.vaiTro != 2)
            {
                return NotFound();
            }

            var now = DateTime.Now;
            var reportEvents = await _context.SuKienHienMau
                .Where(e => e.thoiGianBatDau != null)
                .OrderByDescending(e => e.thoiGianBatDau)
                .ToListAsync();

            // Cập nhật lại trạng thái theo thời gian thực trước khi gửi ra View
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
                    else if (now > endOfDay)
                    {
                        evt.trangThai = "Đã kết thúc";
                    }
                }
                else if (evt.thoiGianBatDau.HasValue && !evt.thoiGianKetThuc.HasValue)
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
    }
}

public class ScreeningRequest
{
    public string maLichHien { get; set; }
    public double? canNang { get; set; }
    public int? chieuCao { get; set; }
    public decimal? chisoBMI { get; set; }
    public string? huyetAp { get; set; }
    public int? mach { get; set; }
    public double? nhietDo { get; set; }
    public string? nhomMau { get; set; }
    public bool cau1 { get; set; }
    public bool cau2 { get; set; }
    public bool cau3 { get; set; }
    public bool cau4 { get; set; }
    public int ketLuan { get; set; }
    public string? lyDo { get; set; }
}

public class BloodCollectionRequest
{
    public string maLichHien { get; set; }
    public string maTuiMau { get; set; }
    public int theTich { get; set; }
    public int thoiGianLay { get; set; }
    public int trangThai { get; set; }
    public string? lyDo { get; set; }
}