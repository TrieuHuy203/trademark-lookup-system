using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;
using IPS.BusinessService.Interfaces;
using IPS.DomainEntities.SHTT;
using IPS.DomainEntities.Security;
using IPS.WebAdmin.Auth;
using System.Linq;

namespace IPS.WebAdmin.Controllers
{
    [HasPermission(AppPermission.AdminPage_Access)]
    public class UserPermissionsController : Controller
    {
        private readonly IUserPermissionService _userPermissionService;
        private readonly IPermissionService _permissionService;
        private readonly IUserService _userService;

        public UserPermissionsController(IUserPermissionService userPermissionService, IPermissionService permissionService, IUserService userService)
        {
            _userPermissionService = userPermissionService;
            _permissionService = permissionService;
            _userService = userService;
        }

        // GET: /UserPermissions
        public async Task<IActionResult> Index(int pageIndex = 1, int pageSize = 10, string? q = null, int? userId = null, int? permissionId = null, int? assignedBy = null, string? assignedByName = null, System.DateTime? assignedDate = null, CancellationToken cancellationToken = default)
        {
            // If assignedBy not provided but assignedByName is, try to resolve user id
            if (!assignedBy.HasValue && !string.IsNullOrWhiteSpace(assignedByName))
            {
                try
                {
                    var users = await _userService.GetPagedUsersAsync(1, 1, null, assignedByName, assignedByName, assignedByName, null, null, null, null, null, null, null, null, null, cancellationToken);
                    if (users != null && users.Data != null && users.Data.Any()) assignedBy = users.Data.First().Id;
                }
                catch { /* swallow - best-effort resolution */ }
            }

            var paged = await _userPermissionService.GetPagedUserPermissionsAsync(pageIndex, pageSize, q, userId, permissionId, assignedBy, assignedDate, cancellationToken);
            // Return explicit view path to avoid lookup issues
            return View("~/Views/UserPermissions/Index.cshtml", paged);
        }

        // GET: /UserPermissions/Search (AJAX partial or full)
        public async Task<IActionResult> Search(int pageIndex = 1, int pageSize = 10, string? q = null, int? userId = null, int? permissionId = null, int? assignedBy = null, string? assignedByName = null, System.DateTime? assignedDate = null, CancellationToken cancellationToken = default)
        {
            // Resolve assignedByName if provided
            if (!assignedBy.HasValue && !string.IsNullOrWhiteSpace(assignedByName))
            {
                try
                {
                    var users = await _userService.GetPagedUsersAsync(1, 1, null, assignedByName, assignedByName, assignedByName, null, null, null, null, null, null, null, null, null, cancellationToken);
                    if (users != null && users.Data != null && users.Data.Any()) assignedBy = users.Data.First().Id;
                }
                catch { }
            }

            var paged = await _userPermissionService.GetPagedUserPermissionsAsync(pageIndex, pageSize, q, userId, permissionId, assignedBy, assignedDate, cancellationToken);

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_List", paged);
            }

            ViewBag.PagedResult = paged;
            // Return explicit view path to avoid lookup issues
            return View("~/Views/UserPermissions/Index.cshtml");
        }

        // GET: /UserPermissions/Create
        public async Task<IActionResult> Create(int? userId = null)
        {
            var permissions = await _permissionService.GetAllPermissionsAsync();
            var model = new IPS.WebAdmin.Models.UserPermissionAssignViewModel
            {
                UserId = userId ?? 0,
                Permissions = permissions
            };

            if (userId.HasValue && userId.Value > 0)
            {
                var user = await _userService.GetUserByIdAsync(userId.Value);
                model.UserDisplayName = user != null ? (string.IsNullOrWhiteSpace(user.FirstName) && string.IsNullOrWhiteSpace(user.LastName) ? user.Email : (user.FirstName + " " + user.LastName).Trim()) : null;
            }

            return PartialView("_Create", model);
        }

        // POST: /UserPermissions/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(IPS.WebAdmin.Models.UserPermissionAssignViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToArray();
                return Json(new { success = false, errors });
            }

            try
            {
                // Normalize raw form value for IsAllowed (handle 'on', 'true', '1') in case model binding behaved unexpectedly
                var isAllowed = model.IsAllowed;
                var isAllowedValues = Request.Form["IsAllowed"]; // StringValues (may contain hidden false + checkbox true)
                if (isAllowedValues.Count > 0)
                {
                    // If any submitted value indicates true, treat as true. This handles hidden false + checkbox true ordering.
                    foreach (var v in isAllowedValues)
                    {
                        if (string.IsNullOrEmpty(v)) continue;
                        if (string.Equals(v, "true", System.StringComparison.OrdinalIgnoreCase) || string.Equals(v, "on", System.StringComparison.OrdinalIgnoreCase) || v == "1")
                        {
                            isAllowed = true; break;
                        }
                        // If value explicitly false, keep checking other values.
                    }
                }
                if (model.PermissionIds != null)
                {
                    foreach (var pid in model.PermissionIds)
                    {
                        // If an override already exists for this user+permission, update it.
                        var existing = await _userPermissionService.GetUserPermissionAsync(model.UserId, pid);
                        if (existing != null)
                        {
                            existing.IsAllowed = isAllowed;
                            existing.AssignedAt = System.DateTime.UtcNow;
                            existing.AssignedBy = model.AssignedBy;
                            await _userPermissionService.UpdateUserPermissionAsync(model.UserId, pid, existing);
                        }
                        else
                        {
                            var up = new UserPermission
                            {
                                UserId = model.UserId,
                                PermissionId = pid,
                                IsAllowed = isAllowed,
                                AssignedAt = System.DateTime.UtcNow,
                                AssignedBy = model.AssignedBy
                            };
                            await _userPermissionService.AddUserPermissionAsync(up);
                        }
                    }
                }

                return Json(new { success = true });
            }
            catch (System.Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // GET: /UserPermissions/Edit?userId=1&permissionId=2
        public async Task<IActionResult> Edit(int userId, int permissionId)
        {
            var permissions = await _permissionService.GetAllPermissionsAsync();
            var up = await _userPermissionService.GetUserPermissionAsync(userId, permissionId);
            var model = new IPS.WebAdmin.Models.UserPermissionEditViewModel
            {
                UserId = userId,
                OriginalPermissionId = permissionId,
                PermissionId = up?.PermissionId ?? permissionId,
                Permissions = permissions,
                IsAllowed = up?.IsAllowed ?? true,
                AssignedAt = up?.AssignedAt ?? System.DateTime.UtcNow,
                AssignedBy = up?.AssignedBy
            };

            var user = await _userService.GetUserByIdAsync(userId);
            ViewBag.UserDisplayName = user != null ? (string.IsNullOrWhiteSpace(user.FirstName) && string.IsNullOrWhiteSpace(user.LastName) ? user.Email : (user.FirstName + " " + user.LastName).Trim()) : null;

            return PartialView("_Edit", model);
        }

        // POST: /UserPermissions/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(IPS.WebAdmin.Models.UserPermissionEditViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToArray();
                return Json(new { success = false, errors });
            }

            try
            {
                // Normalize IsAllowed in case checkbox binding yields unexpected value
                var isAllowed = model.IsAllowed;
                var isAllowedValuesEdit = Request.Form["IsAllowed"];
                if (isAllowedValuesEdit.Count > 0)
                {
                    foreach (var v in isAllowedValuesEdit)
                    {
                        if (string.IsNullOrEmpty(v)) continue;
                        if (string.Equals(v, "true", System.StringComparison.OrdinalIgnoreCase) || string.Equals(v, "on", System.StringComparison.OrdinalIgnoreCase) || v == "1")
                        {
                            isAllowed = true; break;
                        }
                    }
                }

                var updated = new UserPermission
                {
                    UserId = model.UserId,
                    PermissionId = model.PermissionId,
                    IsAllowed = isAllowed,
                    AssignedAt = model.AssignedAt == default ? System.DateTime.UtcNow : model.AssignedAt,
                    AssignedBy = model.AssignedBy
                };

                var result = await _userPermissionService.UpdateUserPermissionAsync(model.UserId, model.OriginalPermissionId, updated);
                return Json(new { success = result });
            }
            catch (System.Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // POST: /UserPermissions/Remove
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(int userId, int permissionId)
        {
            var result = await _userPermissionService.RemoveUserPermissionAsync(userId, permissionId);
            return Json(new { success = result });
        }

        // GET: /UserPermissions/Details?userId=1&permissionId=2
        public async Task<IActionResult> Details(int userId, int permissionId)
        {
            var up = await _userPermissionService.GetUserPermissionAsync(userId, permissionId);
            var permissions = await _permissionService.GetAllPermissionsAsync();
            var permission = permissions != null ? permissions.FirstOrDefault(p => p.Id == permissionId) : null;
            var user = await _userService.GetUserByIdAsync(userId);

            var model = new IPS.WebAdmin.Models.UserPermissionEditViewModel
            {
                UserId = userId,
                OriginalPermissionId = permissionId,
                PermissionId = up?.PermissionId ?? permissionId,
                Permissions = permissions,
                IsAllowed = up?.IsAllowed ?? false,
                AssignedAt = up?.AssignedAt ?? System.DateTime.MinValue,
                AssignedBy = up?.AssignedBy
            };

            ViewBag.UserDisplayName = user != null ? (string.IsNullOrWhiteSpace(user.FirstName) && string.IsNullOrWhiteSpace(user.LastName) ? user.Email : (user.FirstName + " " + user.LastName).Trim()) : null;
            ViewBag.PermissionName = permission?.Name;

            // If AssignedBy exists, try to resolve its display name
            if (up?.AssignedBy != null)
            {
                var abUser = await _userService.GetUserByIdAsync(up.AssignedBy.Value);
                if (abUser != null)
                {
                    ViewBag.AssignedByName = string.IsNullOrWhiteSpace(abUser.FirstName) && string.IsNullOrWhiteSpace(abUser.LastName) ? abUser.Email : (abUser.FirstName + " " + abUser.LastName).Trim();
                }
            }

            return PartialView("_Details", model);
        }
    }
}
