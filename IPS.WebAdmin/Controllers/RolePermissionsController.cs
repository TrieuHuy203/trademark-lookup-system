using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Linq;
using IPS.BusinessService.Interfaces;
using IPS.DomainEntities.SHTT;
using System.Threading;
using System.Security.Claims;
using IPS.WebAdmin.Models;
using IPS.DomainEntities.Security;
using IPS.WebAdmin.Auth;

namespace IPS.WebAdmin.Controllers
{
	[HasPermission(AppPermission.AdminPage_Access)]
	public class RolePermissionsController : Controller
	{
		private readonly IRolePermissionsService _service;
		private readonly IRoleService _roleService;
		private readonly IPermissionService _permissionService;

		public RolePermissionsController(IRolePermissionsService service, IRoleService roleService, IPermissionService permissionService)
		{
			_service = service;
			_roleService = roleService;
			_permissionService = permissionService;
		}

		// GET: /RolePermissions
		public async Task<IActionResult> Index(int page = 1, int pageSize = 10,
			string? roleName = null, string? permissionName = null, int? roleId = null, int? permissionId = null,
			int? assignedBy = null, DateTime? fromDate = null, DateTime? toDate = null, CancellationToken cancellationToken = default)
		{
			var paged = await _service.GetPagedAsync(page, pageSize, roleName, permissionName, roleId, permissionId, assignedBy, fromDate, toDate, cancellationToken);
			if (Request.Headers.TryGetValue("X-Requested-With", out var header) && header == "XMLHttpRequest")
			{
				return PartialView("_List", paged);
			}
			ViewBag.PagedResult = paged;
			return View();
		}

		// POST: /RolePermissions/Create
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Create(IPS.WebAdmin.Models.RolePermissionAssignViewModel vm)
		{
			if (vm == null || vm.PermissionIds == null || !vm.PermissionIds.Any())
				return Json(new { success = false, message = "Vui lòng chọn ít nhất một Permission." });

			var idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
			int? uid = null;
			if (int.TryParse(idClaim, out var parsed)) uid = parsed;

			var now = System.DateTime.UtcNow;

			foreach (var pid in vm.PermissionIds)
			{
				var rp = new RolePermission
				{
					RoleId = vm.RoleId,
					PermissionId = pid,
					CreatedAt = now,
					AssignedBy = uid
				};
				await _service.AddAsync(rp);
			}

			return Json(new { success = true });
		}

		// GET: /RolePermissions/Create
		[HttpGet]
		public async Task<IActionResult> Create(int? roleId = null)
		{
			var roles = await _roleService.GetAllRolesAsync();
			var perms = await _permissionService.GetAllPermissionsAsync();
			var vm = new RolePermissionAssignViewModel
			{
				RoleId = roleId ?? 0,
				Roles = roles,
				Permissions = perms
			};
			return PartialView("_Create", vm);
		}

		// GET: /RolePermissions/Details
		[HttpGet]
		public async Task<IActionResult> Details(int roleId, int permissionId)
		{
			var list = await _service.GetByRoleIdAsync(roleId);
			var rp = list.FirstOrDefault(x => x.PermissionId == permissionId);
			if (rp == null) return NotFound();
			return PartialView("_Detail", rp);
		}

		// GET: /RolePermissions/Edit
		[HttpGet]
		public async Task<IActionResult> Edit(int roleId, int permissionId)
		{
			var rp = await _service.GetAsync(roleId, permissionId);
			if (rp == null) return NotFound();
			var perms = await _permissionService.GetAllPermissionsAsync();
			var vm = new RolePermissionEditViewModel
			{
				RoleId = roleId,
				OriginalPermissionId = rp.PermissionId,
				PermissionIds = new List<int> { rp.PermissionId },
				Permissions = perms
			};
			return PartialView("_Edit", vm);
		}

		// POST: /RolePermissions/Edit
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Edit(IPS.WebAdmin.Models.RolePermissionEditViewModel vm)
		{
			if (vm == null || vm.PermissionIds == null || !vm.PermissionIds.Any()) return Json(new { success = false, message = "Vui lòng chọn ít nhất một Permission." });

			var rp = await _service.GetAsync(vm.RoleId, vm.OriginalPermissionId);
			if (rp == null) return Json(new { success = false, message = "Không tìm thấy bản ghi." });

			// Create new RolePermission entries for each selected permission (repo AddAsync guards duplicates)
			var now = System.DateTime.UtcNow;
			foreach (var pid in vm.PermissionIds)
			{
				if (!await _service.ExistsAsync(vm.RoleId, pid))
				{
					var newRp = new RolePermission
					{
						RoleId = vm.RoleId,
						PermissionId = pid,
						CreatedAt = now,
						AssignedBy = rp.AssignedBy
					};
					await _service.AddAsync(newRp);
				}
			}

			// If original permission is not among selected permissions, remove the old mapping
			if (!vm.PermissionIds.Contains(vm.OriginalPermissionId))
			{
				await _service.RemoveAsync(vm.RoleId, vm.OriginalPermissionId);
			}

			return Json(new { success = true });
		}

		// POST: /RolePermissions/Remove
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Remove(int roleId, int permissionId)
		{
			var result = await _service.RemoveAsync(roleId, permissionId);
			return Json(new { success = result });
		}
	}
}
