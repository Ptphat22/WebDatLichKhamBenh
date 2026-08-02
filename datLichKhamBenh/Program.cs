using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Authentication.Cookies;
using datLichKhamBenh.Data;

var builder = WebApplication.CreateBuilder(args);

// Định nghĩa biến DataDirectory trỏ vào thư mục App_Data ở gốc project
string dataDirectory = Path.Combine(builder.Environment.ContentRootPath, "App_Data");
AppDomain.CurrentDomain.SetData("DataDirectory", dataDirectory);

// 1. Cấu hình DbContext
builder.Services.AddDbContext<datLichKhamBenhContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("datLichKhamBenhContext")
    ?? throw new InvalidOperationException("Connection string 'datLichKhamBenhContext' not found.")));

// 2. Thêm Services vào Container
builder.Services.AddControllersWithViews();
builder.Services.AddSession();

// 3. Cấu hình Cookie Authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/XacThuc/DangNhap";     // Trang chuyển hướng khi chưa đăng nhập
        options.AccessDeniedPath = "/Home/Index";     // Trang chuyển hướng khi không đủ quyền
        options.ExpireTimeSpan = TimeSpan.FromDays(7); // Duy trì đăng nhập 7 ngày (tùy chọn)
    });

var app = builder.Build();

// 4. Cấu hình Pipeline xử lý Request
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// Bắt buộc đặt Session trước Auth nếu có dùng Session
app.UseSession();

// Thứ tự bắt buộc: Authentication -> Authorization
app.UseAuthentication();
app.UseAuthorization();

// 5. Cấu hình Routing
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();