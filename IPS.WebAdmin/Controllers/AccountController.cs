using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Mvc;
using IPS.BusinessService.Services;
using IPS.BusinessService.Interfaces;
using IPS.DomainEntities;
using Microsoft.Extensions.Logging;
using System;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using IPS.WebAdmin.Models;
using Microsoft.AspNetCore.Identity;
using IPS.DomainEntities.SHTT;


namespace IPS.WebAdmin.Controllers
{
  // [windsurf]: Controller xử lý các chức năng xác thực và đăng nhập
  public class AccountController : Controller
  {
    private readonly IConfiguration _configuration;
    private readonly IWebHostEnvironment _env;
    private readonly UserService _userService;
    private readonly IPasswordHasher<UserIpss> _passwordHasher;
    private readonly IUserRoleService _userRoleService;
    private readonly IUserPermissionService _userPermissionService;
    private readonly IRolePermissionsService _rolePermissionsService;
    private readonly IRoleService _roleService;
    private readonly ShttContext _dbContext;
    private readonly ILoginLogService _loginLogService;
    private readonly ILogger<AccountController> _logger;
    // [windsurf]: Danh sách email được phép đăng nhập
    // private readonly List<string> _allowedEmails = new List<string>
    //     {
    //         "hoanghai@gmail.com",
    //         "nguyenphuocnam.1995@gmail.com"
    //     };

    // [windsurf]: Constructor nhận IConfiguration để đọc cấu hình
    public AccountController(IConfiguration configuration,
                 IWebHostEnvironment env,
                 UserService userService,
                 IPasswordHasher<UserIpss> passwordHasher,
                 IUserRoleService userRoleService,
                 IUserPermissionService userPermissionService,
                 IRolePermissionsService rolePermissionsService,
                 IRoleService roleService,
                 ShttContext dbContext,
                 ILoginLogService loginLogService,
                 ILogger<AccountController> logger)
    {
      _configuration = configuration;
      _env = env;
      _userService = userService ?? throw new ArgumentNullException(nameof(userService));
      _passwordHasher = passwordHasher ?? throw new ArgumentNullException(nameof(passwordHasher));
      _userRoleService = userRoleService ?? throw new ArgumentNullException(nameof(userRoleService));
      _userPermissionService = userPermissionService ?? throw new ArgumentNullException(nameof(userPermissionService));
      _rolePermissionsService = rolePermissionsService ?? throw new ArgumentNullException(nameof(rolePermissionsService));
      _roleService = roleService ?? throw new ArgumentNullException(nameof(roleService));
      _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
      _loginLogService = loginLogService ?? throw new ArgumentNullException(nameof(loginLogService));
      _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    // [windsurf]: Action hiển thị form đăng nhập
    [HttpGet]
    [AllowAnonymous] // [windsurf]: Cho phép truy cập mà không cần xác thực
    public IActionResult Login()
    {
      return View();
    }

    // [windsurf]: Action xử lý đăng nhập bằng Google
    // [HttpGet]
    // [AllowAnonymous] // [windsurf]: Cho phép truy cập mà không cần xác thực
    // public IActionResult GoogleLogin()
    // {
    //   var properties = new AuthenticationProperties
    //   {
    //     RedirectUri = Url.Action("GoogleResponse")
    //   };
    //   // giải pháp 2: check thông tin đăng nhập từ google, nếu hợp lệ thì gọi sign in để ghi đè cookie đăng nhập 

    //   // [windsurf]: Lấy thông tin người dùng từ Google
    //   var authenticateResult = await HttpContext.AuthenticateAsync(GoogleDefaults.AuthenticationScheme);
    //   if (!authenticateResult.Succeeded)
    //     return RedirectToAction("Login");

    //   var externalUser = authenticateResult.Principal;

    //   // [windsurf]: Lấy thông tin cơ bản từ tài khoản Google
    //   var email = externalUser.FindFirst(ClaimTypes.Email)?.Value;
    //   var name = externalUser.FindFirst(ClaimTypes.Name)?.Value;
    //   var picture = externalUser.FindFirst("picture")?.Value;

    //   if (string.IsNullOrEmpty(email))
    //     return RedirectToAction("Login");

    //   // [windsurf]: Kiểm tra email có trong danh sách được phép đăng nhập không
    //   if (!_allowedEmails.Contains(email))
    //   {
    //     // [windsurf]: Email không được phép, thông báo lỗi và chuyển về trang đăng nhập
    //     TempData["ErrorMessage"] = "Email chưa được cấp quyền truy cập hệ thống";
    //     await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    //     return RedirectToAction("Login");
    //   }

    //   // [windsurf]: Tạo claims cho người dùng
    //   var claims = new List<Claim>
    //         {
    //             new Claim(ClaimTypes.Email, email),
    //             new Claim(ClaimTypes.Name, name ?? email),
    //         };

    //   // [windsurf]: Thêm claim cho avatar nếu có
    //   if (!string.IsNullOrEmpty(picture))
    //   {
    //     claims.Add(new Claim("picture", picture));
    //   }

    //   // [windsurf]: Tạo identity và đăng nhập
    //   var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
    //   var authProperties = new AuthenticationProperties
    //   {
    //     IsPersistent = true,
    //     ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7)
    //   };

    //   // [windsurf]: Đăng nhập (ghi đè cookie hiện tại nếu có)
    //   await HttpContext.SignInAsync(
    //       CookieAuthenticationDefaults.AuthenticationScheme,
    //       new ClaimsPrincipal(claimsIdentity),
    //       authProperties);

    //   // [windsurf]: Chuyển đến trang chủ sau khi đăng nhập
    //   return RedirectToAction("Index", "Home");
    // }







    // [thanh.trieu]   // [windsurf]: Action đăng nhập nhanh cho Dev Admin  test

    // Hỗ trợ form mặc định tại /Account/Login gửi POST tới đây
    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string email, string password, string? returnUrl = null)
    {
      // Nếu email hoặc password rỗng -> thông báo lỗi
      if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
      {
        TempData["ErrorMessage"] = "Vui lòng nhập email và mật khẩu.";
        ModelState.AddModelError(string.Empty, "Vui lòng nhập email và mật khẩu.");
        return View("Login");
      }

      // Thử tìm user trong database
      var user = await _userService.GetUserByEmailAsync(email);

      // Nếu không tìm thấy user, không dùng đường tắt dev nữa — báo lỗi đăng nhập
      if (user == null)
      {
        TempData["ErrorMessage"] = "Email hoặc mật khẩu không đúng.";
        ModelState.AddModelError(string.Empty, "Email hoặc mật khẩu không đúng.");
        return View("Login");
      }

      

      // Kiểm tra mật khẩu với IPasswordHasher
      var verify = _passwordHasher.VerifyHashedPassword(user, user.Password, password);
      if (verify != PasswordVerificationResult.Success)
      {
        TempData["ErrorMessage"] = "Email hoặc mật khẩu không đúng.";
        ModelState.AddModelError(string.Empty, "Email hoặc mật khẩu không đúng.");
        return View("Login");
      }

      // Nếu tài khoản đã bị soft-delete thì chặn đăng nhập
      if (user.IsDeleted)
      {
        TempData["ErrorMessage"] = "Tài khoản đã bị vô hiệu hóa.";
        ModelState.AddModelError(string.Empty, "Tài khoản đã bị vô hiệu hóa.");
        return View("Login");
      }

      // Kiểm tra tài khoản đã xác thực email hay chưa (yêu cầu mới)
      // BYPASS: Admin email không cần xác thực
      var adminEmail = "tichluy2025@gmail.com";
      if (!user.IsVerifiedEmail && !email.Equals(adminEmail, StringComparison.OrdinalIgnoreCase))
      {
        TempData["ErrorMessage"] = "Tài khoản chưa xác thực email. Vui lòng xác thực trước khi đăng nhập.";
        ModelState.AddModelError(string.Empty, "Tài khoản chưa xác thực email. Vui lòng xác thực trước khi đăng nhập.");
        return View("Login");
      }

      // Tạo claims cơ bản cho user
      var claims = new List<Claim>
      {
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new Claim(ClaimTypes.Email, user.Email ?? string.Empty),
        new Claim(ClaimTypes.Name, (user.FirstName + " " + user.LastName).Trim())
      };

      var userRoles = new List<IPS.DomainEntities.SHTT.Role>();
      bool hasOnlyUserRole = false;

      // --- Nạp roles của user và thêm ClaimTypes.Role ---
      try
      {
        var userRolesPaged = await _userRoleService.GetPagedUserRolesAsync(1, 1000, null, user.Id);
        userRoles = userRolesPaged.Data?.Where(ur => ur.Role != null).Select(ur => ur.Role!).ToList() ?? new List<IPS.DomainEntities.SHTT.Role>();

        hasOnlyUserRole = userRoles.Any() && userRoles.All(r => string.Equals(r.Name, "User", StringComparison.OrdinalIgnoreCase));





        // [windsurf]: Cho phép role "User" đăng nhập; chỉ chặn khi không có role nào
        if (!userRoles.Any())
        {
          TempData["ErrorMessage"] = "Tài khoản không có quyền truy cập hệ thống.";
          ModelState.AddModelError(string.Empty, "Tài khoản không có quyền truy cập hệ thống.");
          return View("Login");
        }

        foreach (var r in userRoles)
        {
          if (!string.IsNullOrWhiteSpace(r.Name))
          {
            claims.Add(new Claim(ClaimTypes.Role, r.Name));
          }
        }

        // --- Tính effective permissions: ghép quyền từ role + ghi đè từ UserPermission ---
        var permissionNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        // Thêm quyền từ role
        foreach (var r in userRoles)
        {
          var rps = await _rolePermissionsService.GetByRoleIdAsync(r.Id);
          foreach (var rp in rps)
          {
            if (rp.Permission != null && !string.IsNullOrWhiteSpace(rp.Permission.Name) && rp.Permission.IsActive)
              permissionNames.Add(rp.Permission.Name);
          }
        }

        // Lấy user-level overrides
        var allUserPerms = await _userPermissionService.GetAllUserPermissionsAsync();
        var myOverrides = allUserPerms.Where(up => up.UserId == user.Id).ToList();
        foreach (var up in myOverrides)
        {
          if (up.Permission == null || string.IsNullOrWhiteSpace(up.Permission.Name)) continue;
          if (up.IsAllowed)
            permissionNames.Add(up.Permission.Name);
          else
            permissionNames.Remove(up.Permission.Name);
        }

        // Đính kèm claim 'permission' cho từng quyền (tùy UI/business cần)
        foreach (var pname in permissionNames)
        {
          claims.Add(new Claim("permission", pname));
        }

        // Debug log: liệt kê roles và permission claims sẽ được gán cho cookie
        try
        {
          var roleNames = userRoles.Select(r => r.Name).Where(n => !string.IsNullOrWhiteSpace(n)).ToList();
          var permList = permissionNames.OrderBy(p => p).ToList();
          _logger.LogInformation("SignIn: userId={UserId}, email={Email}, roles={Roles}, permissions={Permissions}", user.Id, user.Email ?? "", string.Join(',', roleNames), string.Join(',', permList));
        }
        catch (System.Exception ex)
        {
          _logger.LogError(ex, "Error logging sign-in claims for user {UserId}", user.Id);
        }
      }
      catch
      {
        // Không block login nếu tải roles/permissions lỗi
      }

      var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
      var principal = new ClaimsPrincipal(identity);

      var authProperties = new AuthenticationProperties
      {
        IsPersistent = true,
        ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7)
      };

      await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, authProperties);

      // Ghi login log qua service (non-critical)
      _logger.LogInformation("🔍 [AccountController.Login] About to log login - UserId: {UserId}, Email: {Email}", user.Id, user.Email);
      
      var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? Request.Headers["X-Forwarded-For"].ToString();
      var ua = Request.Headers["User-Agent"].ToString();
      var browserId = Request.Cookies["BrowserUniqueId"];
      
      _logger.LogInformation("🔍 [AccountController.Login] Calling LogLoginAsync - IP: {IP}, UserAgent: {UA}", ip, ua);
      await _loginLogService.LogLoginAsync(user.Id, ip ?? "", ua ?? "", source: 0, deviceType: 0, browserId);
      _logger.LogInformation("✅ [AccountController.Login] LogLoginAsync completed");

      // Cập nhật thời gian đăng nhập
      try
      {
        user.TimeLastLogin = DateTime.UtcNow;
        await _userService.UpdateUserAsync(user);
      }
      catch
      {
        // ignore update failure for login flow (non-critical)
      }

      // Xử lý returnUrl giống logic DevAdminLogin
      string? target = returnUrl;
      if (string.IsNullOrEmpty(target))
      {
        target = HttpContext.Request.Query["ReturnUrl"].ToString();
      }

      if (!string.IsNullOrEmpty(target))
      {
        try
        {
          target = Uri.UnescapeDataString(target);
        }
        catch { }
      }

      if (!string.IsNullOrEmpty(target) && Url.IsLocalUrl(target))
      {
        if (!target.StartsWith("/Account/Login", StringComparison.OrdinalIgnoreCase))
        {
          return Redirect(target);
        }
      }

      // [windsurf]: Nếu chỉ có role "User" thì điều hướng về HomeUser/Index
      if (hasOnlyUserRole)
      {
        return RedirectToAction("Index", "HomeUser");
      }

      // [windsurf]: Mặc định điều hướng về trang chủ quản trị
      return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [AllowAnonymous]                           // Cho phép truy cập mà không cần đăng nhập
    [ValidateAntiForgeryToken]                 // Bảo vệ CSRF: form phải có @Html.AntiForgeryToken()
    public async Task<IActionResult> DevAdminLogin(string email, string password, string? returnUrl = null)
    {
      // Dev admin login removed for security: require real DB user credentials.
      // If this endpoint is called (shouldn't be in production), simply forbid.
      return Forbid();
    }

    // [windsurf]: Action đăng xuất
    [HttpGet]
    public async Task<IActionResult> Logout()
    {
      await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
      return RedirectToAction("Login");
    }

    // [windsurf]: Action hiển thị form đăng ký
    [HttpGet]
    [AllowAnonymous]
    public IActionResult Register()
    {
      return View();
    }

    // [windsurf]: Action xử lý đăng ký user mới
    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(string firstName, string lastName, string email, string password, string confirmPassword)
    {
      // Validate input
      if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName) || 
          string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
      {
        TempData["ErrorMessage"] = "Vui lòng điền đầy đủ thông tin.";
        return View();
      }

      if (password != confirmPassword)
      {
        TempData["ErrorMessage"] = "Mật khẩu xác nhận không khớp.";
        return View();
      }

      if (password.Length < 6)
      {
        TempData["ErrorMessage"] = "Mật khẩu phải có ít nhất 6 ký tự.";
        return View();
      }

      // Check if email already exists
      var existingUser = await _userService.GetUserByEmailAsync(email);
      if (existingUser != null)
      {
        TempData["ErrorMessage"] = "Email đã được sử dụng.";
        return View();
      }

      // Create new user with hashed password
      var tempUser = new UserIpss { Email = email };
      var hashedPassword = _passwordHasher.HashPassword(tempUser, password);

      try
      {
        // Create user using UserService
        var (success, errorMessage) = await _userService.CreateUserAsync(
          email: email,
          hashedPassword: hashedPassword,
          firstName: firstName,
          lastName: lastName,
          deviceLimit: 1,
          limitBookmarkList: null,
          limitNhanHieusInBookmarkList: null,
          limitNhanHieuTienTrinhNotification: null,
          balance: 0m,
          isVerifiedEmail: true, // Auto verify for simplicity, or set to false if you want email verification
          logoCompanyPhoto: null
        );

        if (!success)
        {
          TempData["ErrorMessage"] = errorMessage ?? "Đã xảy ra lỗi khi tạo tài khoản.";
          return View();
        }

        // Get the created user to assign role
        var newUser = await _userService.GetUserByEmailAsync(email);
        if (newUser == null)
        {
          TempData["ErrorMessage"] = "Đã xảy ra lỗi khi tạo tài khoản.";
          return View();
        }

        // Assign default "User" role
        var allRoles = await _roleService.GetAllRolesAsync();
        var userRole = allRoles.FirstOrDefault(r => string.Equals(r.Name, "User", StringComparison.OrdinalIgnoreCase));

        if (userRole != null)
        {
          var userRoleAssignment = new IPS.DomainEntities.SHTT.UserRole
          {
            UserId = newUser.Id,
            RoleId = userRole.Id,
            AssignedAt = DateTime.UtcNow,
            AssignedBy = null
          };
          _dbContext.UserRoles.Add(userRoleAssignment);
          await _dbContext.SaveChangesAsync();
        }

        TempData["SuccessMessage"] = "Đăng ký thành công! Vui lòng đăng nhập.";
        return RedirectToAction("Login");
      }
      catch (Exception ex)
      {
        _logger.LogError(ex, "Error creating new user");
        TempData["ErrorMessage"] = "Đã xảy ra lỗi khi tạo tài khoản. Vui lòng thử lại.";
        return View();
      }
    }


  }
}
