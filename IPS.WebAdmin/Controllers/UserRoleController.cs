using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;
using IPS.BusinessService.Interfaces;
using IPS.DomainEntities.SHTT;
using IPS.DomainEntities.Security;
using IPS.WebAdmin.Auth;
using System.Collections.Generic;

namespace IPS.WebAdmin.Controllers
{
    // MVC controller that returns a View to display user roles
    [HasPermission(AppPermission.AdminPage_Access)]
    public class UserRoleController : Controller
    {
        private readonly IUserRoleService _userRoleService;
        private readonly IRoleService _roleService;
        private readonly IUserService _userService;

        public UserRoleController(IUserRoleService userRoleService, IRoleService roleService, IUserService userService)
        {
            _userRoleService = userRoleService;
            _roleService = roleService;
            _userService = userService;
        }

        // GET: /UserRole
        public async Task<IActionResult> Index(int pageIndex = 1, int pageSize = 10, string? search = null, CancellationToken cancellationToken = default)
        {
            var paged = await _userRoleService.GetPagedUserRolesAsync(pageIndex, pageSize, search, null, null, null, cancellationToken);
            return View(paged);
        }

        // GET: /UserRole/Search
        // Supports AJAX partial requests for the list and full page render for initial load
        public async Task<IActionResult> Search(int? userId = null, string? roleSearch = null, int? assignedBy = null, DateTime? assignedDate = null, int pageIndex = 1, int pageSize = 10, CancellationToken cancellationToken = default)
        {
            // Combine search inputs (we currently use a single search string for role fields)
            var search = string.IsNullOrWhiteSpace(roleSearch) ? null : roleSearch;

            var paged = await _userRoleService.GetPagedUserRolesAsync(pageIndex, pageSize, search, userId, assignedBy, assignedDate, cancellationToken);

            // If AJAX request, return partial list only
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_List", paged);
            }

            // Otherwise return full Search page with initial results
            ViewBag.PagedResult = paged;
            return View();
        }

        // GET: /UserRole/Create
        public async Task<IActionResult> Create(int? userId = null)
        {
            var roles = await _roleService.GetAllRolesAsync();
            var model = new IPS.WebAdmin.Models.UserRoleAssignViewModel
            {
                UserId = userId ?? 0,
                Roles = roles
            };

            if (userId.HasValue && userId.Value > 0)
            {
                var user = await _userService.GetUserByIdAsync(userId.Value);
                model.UserDisplayName = user != null ? (string.IsNullOrWhiteSpace(user.FirstName) && string.IsNullOrWhiteSpace(user.LastName) ? user.Email : (user.FirstName + " " + user.LastName).Trim()) : null;
            }
            return PartialView("_Create", model);
        }

        // POST: /UserRole/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(IPS.WebAdmin.Models.UserRoleAssignViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToArray();
                return Json(new { success = false, errors });
            }

            try
            {
                var userRole = new UserRole
                {
                    UserId = model.UserId,
                    RoleId = model.RoleId,
                    AssignedAt = System.DateTime.UtcNow,
                    AssignedBy = null
                };

                await _userRoleService.AddUserRoleAsync(userRole);

                return Json(new { success = true });
            }
            catch (System.Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // GET: /UserRole/Edit?userId=1&roleId=2
        public async Task<IActionResult> Edit(int userId, int roleId)
        {
            var roles = await _roleService.GetAllRolesAsync();
            var model = new IPS.WebAdmin.Models.UserRoleAssignViewModel
            {
                UserId = userId,
                RoleId = roleId,
                OriginalRoleId = roleId,
                Roles = roles
            };
            var user = await _userService.GetUserByIdAsync(userId);
            model.UserDisplayName = user != null ? (string.IsNullOrWhiteSpace(user.FirstName) && string.IsNullOrWhiteSpace(user.LastName) ? user.Email : (user.FirstName + " " + user.LastName).Trim()) : null;
            return PartialView("_Edit", model);
        }

        // POST: /UserRole/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(IPS.WebAdmin.Models.UserRoleAssignViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToArray();
                return Json(new { success = false, errors });
            }

            try
            {
                // If role unchanged, nothing to do
                if (model.OriginalRoleId.HasValue && model.OriginalRoleId.Value == model.RoleId)
                {
                    return Json(new { success = true });
                }

                // Remove old assignment if present
                if (model.OriginalRoleId.HasValue)
                {
                    await _userRoleService.RemoveUserRoleAsync(model.UserId, model.OriginalRoleId.Value);
                }

                // Add new assignment
                var userRole = new UserRole
                {
                    UserId = model.UserId,
                    RoleId = model.RoleId,
                    AssignedAt = System.DateTime.UtcNow,
                    AssignedBy = null
                };
                await _userRoleService.AddUserRoleAsync(userRole);

                return Json(new { success = true });
            }
            catch (System.Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // POST: /UserRole/Remove
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(int userId, int roleId)
        {
            var result = await _userRoleService.RemoveUserRoleAsync(userId, roleId);
            return Json(new { success = result });
        }

        // GET: /UserRole/Details?userId=1&roleId=2
        public async Task<IActionResult> Details(int userId, int roleId)
        {
            // load user and role and userrole info if needed
            var user = await _userService.GetUserByIdAsync(userId);
            var roles = await _roleService.GetAllRolesAsync();
            var role = roles != null ? System.Linq.Enumerable.FirstOrDefault(roles, r => r.Id == roleId) : null;

            // try to find the specific user-role to grab AssignedAt/AssignedBy
            var paged = await _userRoleService.GetPagedUserRolesAsync(1, 1, null, userId, null, null);
            var ur = paged?.Data?.FirstOrDefault(d => d.UserId == userId && d.RoleId == roleId);

            var model = new IPS.WebAdmin.Models.UserRoleDetailViewModel
            {
                UserId = userId,
                UserDisplayName = user != null ? (string.IsNullOrWhiteSpace(user.FirstName) && string.IsNullOrWhiteSpace(user.LastName) ? user.Email : (user.FirstName + " " + user.LastName).Trim()) : null,
                UserEmail = user?.Email,
                RoleId = roleId,
                RoleName = role?.Name,
                RoleDisplayName = role?.DisplayName,
                RoleDescription = role?.Description,
                AssignedAt = ur?.AssignedAt ?? System.DateTime.MinValue,
                AssignedBy = ur?.AssignedBy
            };

            return PartialView("_Details", model);
        }

       
    }
}