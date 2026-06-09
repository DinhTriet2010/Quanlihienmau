using Microsoft.AspNetCore.Mvc;
using QuanLyHienMau.DatabaseServices;
using QuanLyHienMau.Models;
using QuanLyHienMau.Models.Entities;
using System;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace QuanLyHienMau.Controllers
{
    public class AccountController : Controller
    {
        private readonly DbCRUD _crud;

        public AccountController(DbCRUD crud)
        {
            _crud = crud;
        }

        // Phương thức kiểm tra mật khẩu hợp lệ
        private string ValidatePassword(string password)
        {
            if (string.IsNullOrEmpty(password))
            {
                return "Mật khẩu không được để trống!";
            }

            if (password.Length < 6)
            {
                return "Mật khẩu phải có ít nhất 6 ký tự!";
            }

            if (!Regex.IsMatch(password, @"\d"))
            {
                return "Mật khẩu phải chứa ít nhất 1 chữ số (0-9)!";
            }

            if (!Regex.IsMatch(password, @"[a-zA-Z]"))
            {
                return "Mật khẩu phải chứa ít nhất 1 chữ cái (a-z, A-Z)!";
            }

            return string.Empty; // Mật khẩu hợp lệ
        }

        #region ĐĂNG NHẬP
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ProcessLogin(string username, string password)
        {
            var user = await _crud.FindAsync<User>(u => u.tenDangNhap == username && u.matKhau == password);

            if (user != null)
            {
                // Lưu thông tin user vào Session
                HttpContext.Session.SetString("UserId", user.maNguoiDung);
                HttpContext.Session.SetString("UserName", user.tenDangNhap);
                HttpContext.Session.SetString("FullName", user.hoTen ?? "");
                HttpContext.Session.SetInt32("UserRole", user.vaiTro);

                // Redirect dựa trên vai trò
                switch (user.vaiTro)
                {
                    case 1: // Donor (Người hiến máu)
                        return RedirectToAction("Index", "Donor");
                    case 2: // Nhân viên y tế (Medical Staff - Bác sĩ)
                        return RedirectToAction("Index", "Doctor");
                    case 3: // Manager/Admin
                        return RedirectToAction("Index", "Manager");
                    default:
                        return RedirectToAction("Index", "Home");
                }
            }

            ViewBag.Error = "Tài khoản hoặc mật khẩu không chính xác!";
            ViewBag.HasError = true;
            return View("Login");
        }
        #endregion

        #region ĐĂNG KÝ
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ProcessRegister(User newUser, string confirm_password)
        {
            try
            {
                // 1. Kiểm tra định dạng email phải có đuôi @gmail.com
                if (string.IsNullOrEmpty(newUser.tenDangNhap) || !newUser.tenDangNhap.EndsWith("@gmail.com"))
                {
                    ViewBag.ErrorField = "tenDangNhap";
                    ViewBag.Error = "Tài khoản đăng ký phải có định dạng @gmail.com";
                    return View("Register", newUser);
                }

                // 2. Kiểm tra mật khẩu có hợp lệ
                string passwordError = ValidatePassword(newUser.matKhau);
                if (!string.IsNullOrEmpty(passwordError))
                {
                    ViewBag.ErrorField = "matKhau";
                    ViewBag.Error = passwordError;
                    return View("Register", newUser);
                }

                // 3. Kiểm tra mật khẩu xác nhận
                if (newUser.matKhau != confirm_password)
                {
                    ViewBag.ErrorField = "confirm_password";
                    ViewBag.Error = "Mật khẩu xác nhận không khớp!";
                    return View("Register", newUser);
                }

                // 4. Kiểm tra đủ 18 tuổi
                int age = DateTime.Now.Year - newUser.ngaySinh.Year;
                if (newUser.ngaySinh > DateTime.Now.AddYears(-age)) age--;

                if (age < 18)
                {
                    ViewBag.ErrorField = "ngaySinh";
                    ViewBag.Error = "Bạn phải đủ 18 tuổi mới được tham gia hiến máu!";
                    return View("Register", newUser);
                }

                // 5. Kiểm tra độ dài CCCD (12 số)
                if (newUser.cccd?.Length != 12)
                {
                    ViewBag.ErrorField = "cccd";
                    ViewBag.Error = "Số CCCD phải bao gồm đúng 12 chữ số!";
                    return View("Register", newUser);
                }

                // 6. Kiểm tra email hoặc CCCD đã tồn tại
                var existingUser = await _crud.FindAsync<User>(u => u.tenDangNhap == newUser.tenDangNhap || u.cccd == newUser.cccd);
                if (existingUser != null)
                {
                    ViewBag.ErrorField = "general";
                    ViewBag.Error = "Email hoặc số CCCD này đã được đăng ký trước đó!";
                    return View("Register", newUser);
                }

                // 7. Thiết lập thông số mặc định
                // Tự động tăng mã người dùng
                var lastUser = await _crud.GetAllAsync<User>();
                int nextNumber = 1;
                if (lastUser.Count > 0)
                {
                    var userWithMaxId = lastUser
                        .Where(u => u.maNguoiDung != null && u.maNguoiDung.StartsWith("U"))
                        .OrderByDescending(u => {
                            if (int.TryParse(u.maNguoiDung.Substring(1), out int num))
                                return num;
                            return 0;
                        })
                        .FirstOrDefault();
                    
                    if (userWithMaxId != null && int.TryParse(userWithMaxId.maNguoiDung.Substring(1), out int currentNumber))
                    {
                        nextNumber = currentNumber + 1;
                    }
                }
                
                // Gán mã người dùng: U + số tự động tăng
                newUser.maNguoiDung = "U" + nextNumber.ToString().PadLeft(3, '0');
                newUser.vaiTro = 1; // 1 = Donor (Người hiến máu)

                // 8. Lưu vào cơ sở dữ liệu
                bool isCreated = await _crud.CreateAsync(newUser);

                if (isCreated)
                {
                    var newDonor = new Donor { maNguoiHien = newUser.maNguoiDung };
                    await _crud.CreateAsync(newDonor);

                    ViewBag.Success = "Đăng ký tài khoản thành công! Hãy đăng nhập.";
                    return View("Register");
                }

                ViewBag.ErrorField = "general";
                ViewBag.Error = "Có lỗi xảy ra trong quá trình lưu dữ liệu!";
                return View("Register", newUser);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorField = "general";
                ViewBag.Error = "Lỗi hệ thống: " + ex.Message;
                return View("Register", newUser);
            }
        }
        #endregion

        #region ĐĂNG XUẤT
        public IActionResult Logout()
        {
            // Xóa tất cả Session
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
        #endregion

        #region QUÊN MẬT KHẨU

[HttpGet]
public IActionResult ForgotPassword()
{
    return View();
}

// BƯỚC 1: Kiểm tra SĐT (Dùng AJAX gọi từ View)
[HttpPost]
public async Task<JsonResult> CheckPhone(string phone)
{
    var user = await _crud.FindAsync<User>(u => u.soDienThoai == phone);
    if (user != null)
    {
        return Json(new { success = true, cccd = user.cccd });
    }
    return Json(new { success = false });
}

// BƯỚC 1.5: Kiểm tra CCCD (Dùng AJAX gọi từ View)
[HttpPost]
public async Task<JsonResult> CheckCCCD(string phone, string cccd)
{
    var user = await _crud.FindAsync<User>(u => u.soDienThoai == phone && u.cccd == cccd);
    if (user != null)
    {
        return Json(new { success = true });
    }
    return Json(new { success = false });
}

// BƯỚC 3: Xử lý cập nhật mật khẩu mới
[HttpPost]
public async Task<IActionResult> ProcessResetPassword(string phone, string cccd, string newPassword, string confirmPassword)
{
    // GIỮ LẠI SỐ ĐIỆN THOẠI VÀ CCCD ĐỂ VIEW KHÔNG QUAY VỀ BƯỚC 1
    ViewBag.Phone = phone;
    ViewBag.CCCD = cccd;

    // 1. Kiểm tra mật khẩu có hợp lệ
    string passwordError = ValidatePassword(newPassword);
    if (!string.IsNullOrEmpty(passwordError))
    {
        ViewBag.Error = passwordError;
        ViewBag.Step = 3; // Đánh dấu đang ở bước 3 (nhập mật khẩu mới)
        return View("ForgotPassword");
    }

    // 2. Kiểm tra khớp mật khẩu
    if (newPassword != confirmPassword)
    {
        ViewBag.Error = "Mật khẩu xác nhận không khớp!";
        ViewBag.Step = 3; // Đánh dấu đang ở bước 3 (nhập mật khẩu mới)
        return View("ForgotPassword"); 
    }

    try 
    {
        // 3. Tìm người dùng
        var user = await _crud.FindAsync<User>(u => u.soDienThoai == phone && u.cccd == cccd);

        if (user != null)
        {
            user.matKhau = newPassword;
            bool isUpdated = await _crud.UpdateAsync(user);

            if (isUpdated)
            {
               ViewBag.Success = "Đã đổi mật khẩu thành công!";
               return View("ForgotPassword");
            }
            
            ViewBag.Error = "Lỗi khi cập nhật vào cơ sở dữ liệu!";
            ViewBag.Step = 3;
        }
        else 
        {
            ViewBag.Error = "Thông tin không khớp!";
            ViewBag.Step = 2; // Quay về bước 2 (nhập CCCD)
        }
    }
    catch (Exception ex)
    {
        ViewBag.Error = "Lỗi hệ thống: " + ex.Message;
        ViewBag.Step = 3;
    }
    return View("ForgotPassword");
}
#endregion
}}
