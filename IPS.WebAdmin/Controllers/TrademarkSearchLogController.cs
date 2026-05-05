using IPS.BusinessService.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Threading.Tasks;
using IPS.WebAdmin.Models;
using IPS.WebAdmin.DTOs;

namespace IPS.WebAdmin.Controllers
{
  public class TrademarkSearchLogController : Controller
  {
    private readonly TrademarkSearchLogService _trademarkSearchLogService;
    
    /// <summary>
    /// // [windsurf]: Khởi tạo controller với service
    /// </summary>
    /// <param name="trademarkSearchLogService">Service xử lý nghiệp vụ log tìm kiếm nhãn hiệu</param>
    public TrademarkSearchLogController(TrademarkSearchLogService trademarkSearchLogService)
    {
      _trademarkSearchLogService = trademarkSearchLogService;
    }

    /// <summary>
    /// // [windsurf]: Hiển thị danh sách log tìm kiếm nhãn hiệu có phân trang và tìm kiếm
    /// </summary>
    /// <param name="filter">Bộ lọc tìm kiếm</param>
    /// <returns>View hiển thị danh sách log tìm kiếm nhãn hiệu có phân trang và lọc theo các tiêu chí</returns>
    [Authorize(Policy = "Permission:TrademarkSearchLog.View")]
    public async Task<IActionResult> Search(TrademarkSearchLogSearchFilter filter)
    {
      // [windsurf]: Kiểm tra nếu là AJAX request
      if (Request.Method == "GET" && Request.Headers["X-Requested-With"] == "XMLHttpRequest")
      {
        // [windsurf]: Lấy dữ liệu log tìm kiếm nhãn hiệu có phân trang và tìm kiếm
        var pagedResult = await _trademarkSearchLogService.GetPagedTrademarkSearchLogsAsync(
          filter.PageIndex, 
          filter.PageSize, 
          filter.ID, 
          filter.SearchQuery, 
          filter.IP, 
          filter.DateFrom, 
          filter.DateTo);

        // [windsurf]: Trả về partial view cho AJAX request
        return PartialView("_List", pagedResult);
      }

      // [windsurf]: Trả về view đầy đủ cho request thông thường (không phải AJAX)
      return View();
    }

    /// <summary>
    /// // [windsurf]: Hiển thị thông tin chi tiết của log tìm kiếm nhãn hiệu
    /// </summary>
    /// <param name="id">ID của log tìm kiếm nhãn hiệu</param>
    /// <returns>View hiển thị thông tin chi tiết log tìm kiếm nhãn hiệu</returns>
    [Authorize(Policy = "Permission:TrademarkSearchLog.View")]
    public async Task<IActionResult> Details(long id)
    {
      var trademarkSearchLog = await _trademarkSearchLogService.GetTrademarkSearchLogByIdAsync(id);
      if (trademarkSearchLog == null)
      {
        return NotFound();
      }
      return View(trademarkSearchLog);
    }
    
    /// <summary>
    /// // [windsurf]: API endpoint để lấy thông tin chi tiết log tìm kiếm nhãn hiệu dạng DTO
    /// </summary>
    /// <param name="id">ID của log tìm kiếm nhãn hiệu</param>
    /// <returns>Thông tin chi tiết log tìm kiếm nhãn hiệu dạng DTO</returns>
    [HttpGet]
    [Authorize(Policy = "Permission:TrademarkSearchLog.View")]
    public async Task<IActionResult> GetTrademarkSearchLogDTO(long id)
    {
      try 
      {
        var log = await _trademarkSearchLogService.GetTrademarkSearchLogByIdAsync(id);
        if (log == null)
        {
          return NotFound();
        }
        
        // Chuyển đổi từ entity sang DTO
        var logDTO = new TrademarkSearchLogDTO
        {
          Id = log.Id,
          SearchQuery = log.SearchQuery ?? "",
          Ip = log.Ip ?? "",
          UserAgent = log.UserAgent,
          TimeCreated = log.TimeCreated,
          MillisecondsResult = log.MillisecondsResult,
          SearchResultCount = log.SearchResultCount,
          LuceneDuration = log.LuceneDuration,
          UserIpsid = log.UserIpsid,
          BrowserUniqueId = log.BrowserUniqueId,
          LuceneResultCount = log.LuceneResultCount,
          Ipcountry = log.Ipcountry
        };
        
        return Ok(logDTO);
      }
      catch (Exception ex)
      {
        return StatusCode(500, new { message = "Lỗi khi lấy thông tin log tìm kiếm: " + ex.Message });
      }
    }
  }
}
