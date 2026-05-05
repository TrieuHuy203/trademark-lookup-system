using IPS.BusinessService.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using IPS.WebAdmin.Models;
using Microsoft.AspNetCore.Identity;
using IPS.DomainEntities.SHTT;
using IPS.DomainEntities.Security;
using IPS.WebAdmin.Auth;

namespace IPS.WebAdmin.Controllers
{
    public class UserController : Controller
    {
  private readonly UserService _userService;
  private readonly IPasswordHasher<UserIpss> _passwordHasher;
  private readonly Microsoft.AspNetCore.Hosting.IWebHostEnvironment _env;
    
    /// <summary>
    /// Khởi tạo controller với service
    /// </summary>
    /// <param name="userService">Service xử lý nghiệp vụ người dùng</param>
    public UserController(UserService userService, IPasswordHasher<UserIpss> passwordHasher, Microsoft.AspNetCore.Hosting.IWebHostEnvironment env)
    {
      _userService = userService;
      _passwordHasher = passwordHasher;
      _env = env;
    }

    /// <summary>
    /// Hiển thị danh sách người dùng có phân trang và tìm kiếm
    /// </summary>
    /// <param name="filter"></param>
    /// <returns>View hiển thị danh sách người dùng có phân trang và lọc theo các tiêu chí</returns>
    [HasPermission(AppPermission.User_View)]
    public async Task<IActionResult> Search(UserSearchFilter filter)
    {
      // Kiểm tra nếu là AJAX request
    if (Request.Method == "GET" && Request.Headers["X-Requested-With"] == "XMLHttpRequest")
      {
        // Lấy dữ liệu người dùng có phân trang và tìm kiếm (bao gồm LastName, FirstName và trạng thái IsVerifiedEmail)
        var pagedResult = await _userService.GetPagedUsersAsync(filter.PageIndex, filter.PageSize, filter.ID, filter.Email, filter.LastName, filter.FirstName, filter.IsVerifiedEmail, filter.DateFrom, filter.DateTo, filter.RoleId, filter.LastLoginFrom, filter.LastLoginTo, filter.BalanceMin, filter.BalanceMax, filter.Q);

        // Trả về partial view cho AJAX request
        return PartialView("_List", pagedResult);
      }

      // Nếu request bình thường, cần gửi danh sách roles để render select filter và giữ lại filter hiện tại
      try
      {
        var roles = await _userService.GetAllRolesAsync();
        ViewBag.Roles = roles.Select(r => new IPS.WebAdmin.Models.RoleDto { Id = r.Id, Name = r.Name, DisplayName = r.DisplayName }).ToList();
      }
      catch
      {
        ViewBag.Roles = new List<IPS.WebAdmin.Models.RoleDto>();
      }

      // Trả về view đầy đủ cho request thông thường (không phải AJAX). Truyền filter để giữ giá trị trên form
      return View(filter);
    }

    /// <summary>
    /// Hiển thị thông tin chi tiết của người dùng
    /// </summary>
    /// <param name="id">ID của người dùng</param>
    /// <returns>View hiển thị thông tin chi tiết người dùng</returns>
    public IActionResult Details(int id)
    {
      // Nếu muốn xem trực tiếp trang Details, tải dữ liệu và hiển thị view
      var user = _userService.GetUserByIdAsync(id).GetAwaiter().GetResult();
      if (user == null) return NotFound();
      try
      {
        var roles = _userService.GetRolesForUserAsync(id).GetAwaiter().GetResult();
        if (roles != null && roles.Count > 0)
        {
          ViewBag.Roles = roles.Select(r => new IPS.WebAdmin.Models.RoleDto { Id = r.Id, Name = r.Name, DisplayName = r.DisplayName }).ToList();
        }
      }
      catch
      {
        // swallow
      }
      return View(user);
    }

    /// <summary>
    /// Trả về partial view chi tiết người dùng (dùng để load inline trên trang danh sách)
    /// </summary>
    [HasPermission(AppPermission.User_View)]
    [HttpGet]
    public async Task<IActionResult> DetailsPartial(int id)
    {
      var user = await _userService.GetUserByIdAsync(id);
      if (user == null) return NotFound();
      try
      {
        var roles = await _userService.GetRolesForUserAsync(id);
        if (roles != null && roles.Count > 0)
        {
          ViewBag.Roles = roles.Select(r => new IPS.WebAdmin.Models.RoleDto { Id = r.Id, Name = r.Name, DisplayName = r.DisplayName }).ToList();
        }
      }
      catch
      {
        // swallow
      }
      return PartialView("_DetailsPartial", user);
    }
    
    /// <summary>
    /// API lấy thông tin chi tiết người dùng dạng JSON
    /// </summary>
    /// <param name="id">ID của người dùng</param>
    /// <returns>Thông tin chi tiết người dùng dạng JSON</returns>
    [HasPermission(AppPermission.User_View)]
    [HttpGet]
    [Route("User/GetDetails/{id}")]
    public async Task<IActionResult> GetDetails(int id)
    {
      // [windsurf]: Lấy thông tin người dùng từ database
      var user = await _userService.GetUserByIdAsync(id);
      if (user == null)
      {
        return NotFound();
      }
      
      // [windsurf]: Xử lý định dạng thời gian có null check
      string? timeLastLoginFormatted = null;
      if (user.TimeLastLogin.HasValue)
      {
        timeLastLoginFormatted = user.TimeLastLogin.Value.ToString("dd/MM/yyyy HH:mm:ss");
      }
      
      string? timeLastChangePasswordFormatted = null;
      if (user.TimeLastChangePassword.HasValue)
      {
        timeLastChangePasswordFormatted = user.TimeLastChangePassword.Value.ToString("dd/MM/yyyy HH:mm:ss");
      }
      
      // [windsurf]: Tạo DTO với thông tin đã định dạng để client hiển thị
      var userDto = new UserDetailDto
      {
        Id = user.Id,
        FirstName = user.FirstName ?? string.Empty,
        LastName = user.LastName ?? string.Empty,
        Email = user.Email ?? string.Empty,
        Balance = user.Balance,
        BalanceFormatted = user.Balance.ToString("N0") + " VNĐ",
        IsVerifiedEmail = user.IsVerifiedEmail,
        
        TimeCreated = user.TimeCreated,
        TimeCreatedFormatted = user.TimeCreated.ToString("dd/MM/yyyy HH:mm:ss"),
        TimeLastLogin = user.TimeLastLogin,
        TimeLastLoginFormatted = timeLastLoginFormatted,
        TimeLastChangePassword = user.TimeLastChangePassword,
        TimeLastChangePasswordFormatted = timeLastChangePasswordFormatted,
        
        DeviceLimit = user.DeviceLimit,
        LimitBookmarkList = user.LimitBookmarkList
      };
      // Lấy role của user và thêm vào DTO
      try
      {
        var roles = await _userService.GetRolesForUserAsync(id);
        if (roles != null && roles.Count > 0)
        {
          userDto.Roles = roles.Select(r => new RoleDto { Id = r.Id, Name = r.Name, DisplayName = r.DisplayName }).ToList();
        }
      }
      catch
      {
        // im lặng nếu không lấy được role, không ảnh hưởng tới phần hiển thị chi tiết
      }
      
      return Json(userDto);
    }


/// <summary>
///[T.T] // thêm người dùng mới
/// </summary>
/// <returns></returns>
    // GET: User/Create
    [HasPermission(AppPermission.User_Create)]
    [HttpGet]
    public IActionResult Create()
    {
      return View(new UserCreateModel());
    }

    // POST: User/Create
    [HasPermission(AppPermission.User_Create)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(UserCreateModel model)
    {
      if (!ModelState.IsValid)
      {
        return View(model);
      }

      // Hash mật khẩu
      var tempUser = new UserIpss();
      var hashed = _passwordHasher.HashPassword(tempUser, model.Password);

       /// <summary>Logic xử ký lưu ảnh </summary>
      string? logoPath = null;
      if (model.LogoCompanyPhotoFile != null && model.LogoCompanyPhotoFile.Length > 0)
      {
          var uploads = System.IO.Path.Combine(_env.WebRootPath ?? "wwwroot", "uploads", "user-logos");
          if (!System.IO.Directory.Exists(uploads)) System.IO.Directory.CreateDirectory(uploads);
          var fileName = System.IO.Path.GetFileNameWithoutExtension(model.LogoCompanyPhotoFile.FileName);
          var ext = System.IO.Path.GetExtension(model.LogoCompanyPhotoFile.FileName);
          var safeName = fileName + "_" + Guid.NewGuid().ToString("N") + ext;
          var filePath = System.IO.Path.Combine(uploads, safeName);
          using (var stream = System.IO.File.Create(filePath))
          {
              await model.LogoCompanyPhotoFile.CopyToAsync(stream);
          }
          logoPath = "/uploads/user-logos/" + safeName;
      }

      var (success, error) = await _userService.CreateUserAsync(
          model.Email,
          hashed,
          model.FirstName,
          model.LastName,
          model.DeviceLimit,
          model.LimitBookmarkList,
          model.LimitNhanHieusInBookmarkList,
          model.LimitNhanHieuTienTrinhNotification,
          model.Balance,
          model.IsVerifiedEmail,
          logoPath);
      if (!success)
      {
        ModelState.AddModelError(nameof(model.Email), error ?? "Tạo user thất bại");
        return View(model);
      }

      return RedirectToAction("Search");
    }


/// <summary>
/// [T.T] // sửa thông tin người dùng
/// </summary>
/// <param name="id"></param>
/// <returns></returns>
    // GET: User/Edit/{id}
    [HasPermission(AppPermission.User_Edit)]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
      var user = await _userService.GetUserByIdAsync(id); // Lấy thông tin người dùng từ database
      if (user == null) return NotFound(); // Nếu không tìm thấy user thì trả về 404

      var model = new IPS.WebAdmin.Models.UserEditModel 
      {
        Id = user.Id,
        Email = user.Email,
        FirstName = user.FirstName,
        LastName = user.LastName,
        DeviceLimit = user.DeviceLimit,
        LimitBookmarkList = user.LimitBookmarkList,
        LimitNhanHieusInBookmarkList = user.LimitNhanHieusInBookmarkList,
        LimitNhanHieuTienTrinhNotification = user.LimitNhanHieuTienTrinhNotification,
        Balance = user.Balance,
        IsVerifiedEmail = user.IsVerifiedEmail,
        ExistingLogoPath = user.LogoCompanyPhoto
      ,
        IsDeleted = user.IsDeleted
      };

      return View(model);
    }

    // POST: User/Edit
    [HasPermission(AppPermission.User_Edit)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(IPS.WebAdmin.Models.UserEditModel model)
    {
      if (!ModelState.IsValid)
      {
        return View(model);
      }



// xử lý upload ảnh
      string? logoPath = model.ExistingLogoPath;
      if (model.LogoCompanyPhotoFile != null && model.LogoCompanyPhotoFile.Length > 0)
      {
        var uploads = System.IO.Path.Combine(_env.WebRootPath ?? "wwwroot", "uploads", "user-logos");
        if (!System.IO.Directory.Exists(uploads)) System.IO.Directory.CreateDirectory(uploads);
        var fileName = System.IO.Path.GetFileNameWithoutExtension(model.LogoCompanyPhotoFile.FileName);
        var ext = System.IO.Path.GetExtension(model.LogoCompanyPhotoFile.FileName);
        var safeName = fileName + "_" + Guid.NewGuid().ToString("N") + ext;
        var filePath = System.IO.Path.Combine(uploads, safeName);
        using (var stream = System.IO.File.Create(filePath))
        {
          await model.LogoCompanyPhotoFile.CopyToAsync(stream);
        }
        logoPath = "/uploads/user-logos/" + safeName;
      }

      
      var userToUpdate = new UserIpss
      {
        Id = model.Id,
        Email = model.Email,
        FirstName = model.FirstName,
        LastName = model.LastName,
        DeviceLimit = model.DeviceLimit,
        LimitBookmarkList = model.LimitBookmarkList,
        LimitNhanHieusInBookmarkList = model.LimitNhanHieusInBookmarkList,
        LimitNhanHieuTienTrinhNotification = model.LimitNhanHieuTienTrinhNotification,
        Balance = model.Balance ?? 0m,
        IsVerifiedEmail = model.IsVerifiedEmail,
        LogoCompanyPhoto = logoPath
      };

      // If password provided, hash it
      if (!string.IsNullOrEmpty(model.Password))
      {
        var temp = new UserIpss();
        userToUpdate.Password = _passwordHasher.HashPassword(temp, model.Password);
      }

      var (success, error) = await _userService.UpdateUserAsync(userToUpdate);
      if (!success)
      {
        ModelState.AddModelError(string.Empty, error ?? "Cập nhật thất bại");
        return View(model);
      }

      return RedirectToAction("Search");
    }


//// [T.T] xóa người dùng
    // POST: User/Delete/{id}
    [HasPermission(AppPermission.User_Delete)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
      var (success, error) = await _userService.DeleteUserAsync(id);
      if (!success)
      {
        TempData["Error"] = error ?? "Xóa thất bại";
      }
      return RedirectToAction("Search"); 
    }

    /// <summary>
    /// Chuyển trạng thái xóa / khôi phục người dùng (soft-delete toggle)
    /// </summary>
    [HasPermission(AppPermission.User_Edit)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleStatus(int id)
    {
      try
      {
        var (success, error) = await _userService.ToggleDeletedAsync(id);
        if (!success)
        {
          TempData["Error"] = error ?? "Thao tác thất bại";
        }
        else
        {
          TempData["Success"] = "Cập nhật trạng thái người dùng thành công";
        }
      }
      catch (Exception ex)
      {
        TempData["Error"] = ex.Message;
      }
      return RedirectToAction("Search");
    }
  }
}
