using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using IPS.BusinessService.Interfaces;
using IPS.DomainEntities.Common;
using IPS.DomainEntities.SHTT;
using IPS.DomainEntities.Security;
using IPS.WebAdmin.Auth;
using System;

namespace IPS.WebAdmin.Controllers
{
    [Route("Role")]
    [Route("Roles")]
    [HasPermission(AppPermission.AdminPage_Access)]
    public class RoleController : Controller
    {
        private readonly IRoleService _roleService;

        public RoleController(IRoleService roleService)
        {
            _roleService = roleService;
        }

        [HttpGet("")]
        [HttpGet("Index")]
        public async Task<IActionResult> Index(string? q = null, string? displayName = null, bool? isSystem = null, DateTime? fromDate = null, DateTime? toDate = null, int page = 1, int pageSize = 10)
        {
            PagedResult<Role> paged = await _roleService.GetPagedRolesAsync(q, displayName, isSystem, fromDate, toDate, page, pageSize);

            if (Request.Headers.TryGetValue("X-Requested-With", out var header) && header == "XMLHttpRequest")
            {
                return PartialView("_List", paged);
            }

            return View(paged);
        }

        // GET: /Role/Create
        [HttpGet("Create")]
        public IActionResult Create()
        {
            var model = new Role { IsSystem = false, CreatedAt = DateTime.UtcNow };
            return View(model);
        }

        // POST: /Role/Create
        [HttpPost("Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Role model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            await _roleService.UpsertRoleAsync(model);
            TempData["Success"] = "Lưu vai trò thành công.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Role/Edit/{id}
        [HttpGet("Edit/{id}")]
        public async Task<IActionResult> Edit(int id)
        {
            var role = await _roleService.GetRoleByIdAsync(id);
            if (role == null)
            {
                return NotFound();
            }

            return View(role);
        }

        // POST: /Role/Edit/{id}
        [HttpPost("Edit/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Role model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                await _roleService.UpsertRoleAsync(model);
                TempData["Success"] = "Cập nhật vai trò thành công.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }
        }

        // POST: /Role/Remove
        [HttpPost("Remove")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(int id)
        {
            try
            {
                var success = await _roleService.RemoveRoleAsync(id);
                if (!success)
                {
                    return Json(new { success = false, message = "Không thể xóa role (có thể là role hệ thống hoặc đang được sử dụng)." });
                }

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}
