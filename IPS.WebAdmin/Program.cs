using IPS.WebAdmin.Extensions;
using System.Text.RegularExpressions;
using IPS.DAL.Repositories;
using IPS.DomainEntities;
using IPS.BusinessService.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.AspNetCore.Mvc; 
using Microsoft.Extensions.DependencyInjection;
using IPS.BusinessService.Interfaces;
using IPS.DomainEntities.SHTT;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using System.Linq;
using System.Xml.Linq; 


var builder = WebApplication.CreateBuilder(args);

// Đăng ký DbContext ShttContext cho AI Voucher
builder.Services.AddDbContext<IPS.DomainEntities.ShttContext>(options =>
  options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// [windsurf]: Thêm các dịch vụ ứng dụng
builder.Services.AddApplicationServices(builder.Configuration);

// [windsurf]: Thêm xác thực
builder.Services.AddApplicationAuthentication(builder.Configuration);

// [windsurf]: Thêm MVC
builder.Services.AddControllersWithViews();

// [windsurf]: Thêm HttpClientFactory cho ChatGPT API

// Đăng ký ImageCompareService sử dụng HttpClient
builder.Services.AddHttpClient<ImageCompareService>();
builder.Services.AddHttpClient();

// [windsurf]: Thêm cấu hình CORS
builder.Services.AddCors(options =>
{
  options.AddPolicy("AllowAll", policy =>
  {
    policy.AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
  });
});

// grok: Thêm dịch vụ caching vào ứng dụng
builder.Services.AddMemoryCache();

// [windsurf]: Thêm Session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(20);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// [windsurf]: Thêm VNPayService
builder.Services.AddScoped<VNPayService>();

// [windsurf]: Thêm PaymentService
builder.Services.AddScoped<PaymentService>();

// [windsurf]: Thêm AdminActivityLogService (dependency của PaymentService)
builder.Services.AddScoped<AdminActivityLogService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
  app.UseExceptionHandler("/Home/Error");
  // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
  app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// [windsurf]: Sử dụng Session middleware
app.UseSession();

// [windsurf]: Đặt UseCors đúng vị trí sau UseRouting
app.UseCors("AllowAll");

// [windsurf]: Thêm UseAuthentication trước UseAuthorization
app.UseAuthentication();
app.UseAuthorization();

// [windsurf]: Cấu hình endpoint SVG
app.MapSvgEndpoints();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// --- Development-only: ensure a dev admin user exists in DB (seed) ---
// WARNING: This creates a user with a known password for convenience in development only.
// Change `devEmail`/`devPassword` here if you need to control the credentials.
if (app.Environment.IsDevelopment())
{
  try
  {
    using var scope = app.Services.CreateScope();
    var services = scope.ServiceProvider;
    var logger = services.GetService<ILoggerFactory>()?.CreateLogger("DevSeed") as ILogger;

    var userService = services.GetRequiredService<IUserService>();
    var roleService = services.GetRequiredService<IRoleService>();
    var userRoleService = services.GetRequiredService<IUserRoleService>();
    var passwordHasher = services.GetRequiredService<IPasswordHasher<UserIpss>>();

    // Edit these values if you want a different dev account
    var devEmail = "tichluy2025@gmail.com";
    var devPassword = "dev123321"; // CHANGE THIS IN PRODUCTION! Only for local development
    var adminRoleName = "Admin";

    var existing = await userService.GetUserByEmailAsync(devEmail);
    if (existing == null)
    {
      // Hash password
      var tmp = new UserIpss { Email = devEmail };
      var hashed = passwordHasher.HashPassword(tmp, devPassword);
      var (success, err) = await userService.CreateUserAsync(devEmail, hashed, "Dev", "Admin", 5, null, null, null, 0m, true, null);
      if (logger != null) logger.LogInformation("DevSeed: created user {Email} success={Success} err={Err}", devEmail, success, err);
    }

    // Ensure Admin role exists
    var adminRole = (await roleService.GetAllRolesAsync()).FirstOrDefault(r => string.Equals(r.Name, adminRoleName, System.StringComparison.OrdinalIgnoreCase));
    if (adminRole == null)
    {
      var role = new Role { Name = adminRoleName, DisplayName = "Administrator", IsSystem = true, CreatedAt = DateTime.UtcNow };
      await roleService.UpsertRoleAsync(role);
      adminRole = (await roleService.GetAllRolesAsync()).FirstOrDefault(r => string.Equals(r.Name, adminRoleName, System.StringComparison.OrdinalIgnoreCase));
      if (logger != null) logger.LogInformation("DevSeed: created role {Role}", adminRoleName);
    }

    // Assign user to Admin role if not already
    var user = await userService.GetUserByEmailAsync(devEmail);
    if (user != null && adminRole != null)
    {
      // check existing assignment
      var userRoles = await userRoleService.GetPagedUserRolesAsync(1, 1000, null, user.Id);
      var has = userRoles.Data?.Any(ur => ur.Role != null && ur.Role.Id == adminRole.Id) == true;
      if (!has)
      {
        var ur = new UserRole { UserId = user.Id, RoleId = adminRole.Id, AssignedAt = DateTime.UtcNow, AssignedBy = user.Id };
        await userRoleService.AddUserRoleAsync(ur);
        if (logger != null) logger.LogInformation("DevSeed: assigned user {Email} to role {Role}", devEmail, adminRoleName);
      }
    }
  }
  catch (Exception ex)
  {
    var lf = app.Services.GetService<ILogger<Program>>();
    lf?.LogError(ex, "DevSeed: error during seeding dev admin user");
  }
}

app.Run();
