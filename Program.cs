using Microsoft.EntityFrameworkCore;
using QuanLyHienMau.Data; 
using QuanLyHienMau.DatabaseServices; // Để hệ thống nhận diện DbCRUD
using QuanLyHienMau.Services; // Đăng ký Background Services

var builder = WebApplication.CreateBuilder(args);

// --- 1. KẾT NỐI DATABASE ---
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// --- 2. ĐĂNG KÝ CÁC DỊCH VỤ (SERVICES) ---
builder.Services.AddControllersWithViews();

// Đăng ký phễu CRUD trung tâm để AccountController có thể sử dụng
builder.Services.AddScoped<DbCRUD>();

// Đăng ký Background Service để tự động cập nhật trạng thái sự kiện
builder.Services.AddHostedService<EventStatusUpdaterService>();

// Kích hoạt Session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Đăng ký HttpContextAccessor để truy cập Session trong Controller
builder.Services.AddHttpContextAccessor(); 

var app = builder.Build();

// --- 3. CẤU HÌNH PIPELINE (MIDDLEWARE) ---
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles(); // Đảm bảo các file CSS/Images trong wwwroot hoạt động

// Kích hoạt Session
app.UseSession();

app.UseRouting();

app.UseAuthorization();

// Cấu hình đường dẫn mặc định
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();