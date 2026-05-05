using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using IPS.BusinessService.Interfaces;
using IPS.DomainEntities.Common;
using IPS.DomainEntities.SHTT;
using IPS.DomainEntities.Security;
using IPS.WebAdmin.Auth;

namespace IPS.WebAdmin.Controllers
{
	// Controller đơn giản để hiển thị danh sách Permissions
	[Route("Permission")]
	[Route("Permissions")]
	[HasPermission(AppPermission.AdminPage_Access)]
	public class PermissionController : Controller
	{
		private readonly IPermissionService _permissionService;
		private readonly Microsoft.Extensions.Logging.ILogger<PermissionController> _logger;

		public PermissionController(IPermissionService permissionService, Microsoft.Extensions.Logging.ILogger<PermissionController> logger)
		{
			_permissionService = permissionService;
			_logger = logger;
		}

		// GET: /Permission or /Permissions
		// Hỗ trợ query 'q' (tìm kiếm), 'page' và 'pageSize'
		[HttpGet("")]
		[HttpGet("Index")]
		public async Task<IActionResult> Index(string? q = null, string? displayName = null, bool? isActive = null, DateTime? fromDate = null, DateTime? toDate = null, int page = 1, int pageSize = 10)
		{
			// Gọi service để lấy kết quả phân trang
			PagedResult<Permission> paged = await _permissionService.GetPagedPermissionsAsync(q, displayName, isActive, fromDate, toDate, page, pageSize);

			// If this is an AJAX request (search form triggers AJAX), return the partial list fragment
			if (Request.Headers.TryGetValue("X-Requested-With", out var header) && header == "XMLHttpRequest")
			{
				return PartialView("_List", paged);
			}

			return View(paged);
		}

	

	
		
	}
}

