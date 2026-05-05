using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using IPS.DomainEntities;
using IPS.DomainEntities.SHTT;
using IPS.DomainEntities.Common;
using System.Threading.Tasks;
using System.Linq;
using System.Text.Json;

namespace IPS.WebAdmin.Controllers
{
    public class AdminLogController : Controller
    {
        private readonly ShttContext _context;

        public AdminLogController(ShttContext context)
        {
            _context = context;
        }

        // GET: /AdminLog/Index - Xem tất cả logs
        public async Task<IActionResult> Index(string entityName = "", string actionType = "", int pageIndex = 1, int pageSize = 10)
        {
            try
            {
                var query = _context.AdminActivityLogs.AsQueryable();

                if (!string.IsNullOrEmpty(entityName))
                {
                    query = query.Where(l => l.EntityName.Contains(entityName));
                    ViewBag.FilterEntity = entityName;
                }

                if (!string.IsNullOrEmpty(actionType))
                {
                    query = query.Where(l => l.Action == actionType);
                    ViewBag.FilterAction = actionType;
                }

                var totalCount = await query.CountAsync();

                var logs = await query
                    .OrderByDescending(l => l.TimeCreated)
                    .Skip((pageIndex - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                var pagedResult = new PagedResult<AdminActivityLog>(pageSize, pageIndex, logs, totalCount);
                
                // Kiểm tra nếu là AJAX request thì trả về partial view
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return PartialView("_List", pagedResult);
                }
                
                // Nếu không phải AJAX request, trả về full view với dữ liệu initial
                ViewBag.PagedResult = pagedResult;
                return View(pagedResult);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        // GET: /AdminLog/Details/5 - Xem chi tiết 1 log
        public async Task<IActionResult> Details(long id)
        {
            var log = await _context.AdminActivityLogs.FindAsync(id);
            if (log == null)
                return NotFound();

            return View(log);
        }

        // GET: /AdminLog/TestConnection - Kiểm tra connection
        [HttpGet]
        public async Task<IActionResult> TestConnection()
        {
            try
            {
                var totalCount = await _context.AdminActivityLogs.CountAsync();
                var allLogs = await _context.AdminActivityLogs
                    .OrderByDescending(l => l.TimeCreated)
                    .Take(5)
                    .ToListAsync();

                return Json(new 
                { 
                    success = true,
                    totalRecords = totalCount,
                    sampleLogs = allLogs.Select(l => new {
                        l.Id,
                        l.Action,
                        l.EntityName,
                        l.EntityId,
                        l.TimeCreated
                    })
                });
            }
            catch (Exception ex)
            {
                return Json(new 
                { 
                    success = false,
                    error = ex.Message,
                    stackTrace = ex.StackTrace
                });
            }
        }
    }
}
