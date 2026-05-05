using IPS.BusinessService.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Threading.Tasks;
using IPS.WebAdmin.Models;
using IPS.WebAdmin.DTOs;

namespace IPS.WebAdmin.Controllers
{
  // [windsurf]: Controller xử lý các request liên quan đến NhanhieuBookmark
  public class NhanhieuBookmarkController : Controller
  {
    private readonly NhanhieuBookmarkService _nhanhieuBookmarkService;
    
    // [windsurf]: Khởi tạo controller với service
    // [windsurf]: @param nhanhieuBookmarkService: Service xử lý nghiệp vụ bookmark nhãn hiệu
    public NhanhieuBookmarkController(NhanhieuBookmarkService nhanhieuBookmarkService)
    {
      _nhanhieuBookmarkService = nhanhieuBookmarkService;
    }

    // [windsurf]: Hiển thị danh sách bookmark nhãn hiệu có phân trang và tìm kiếm
    // [windsurf]: @param filter: Các điều kiện lọc và phân trang
    // [windsurf]: @returns: View hiển thị danh sách bookmark nhãn hiệu có phân trang và lọc theo các tiêu chí
    [Authorize(Policy = "Permission:NhanhieuBookmark.View")]
    public async Task<IActionResult> Search(NhanhieuBookmarkSearchFilter filter)
    {
      // Kiểm tra nếu là AJAX request
      if (Request.Method == "GET" && Request.Headers["X-Requested-With"] == "XMLHttpRequest")
      {
        // Lấy dữ liệu bookmark nhãn hiệu có phân trang và tìm kiếm
        var pagedResult = await _nhanhieuBookmarkService.GetPagedNhanhieuBookmarksAsync(
            filter.PageIndex, 
            filter.PageSize, 
            filter.ListId, 
            filter.SoDon, 
            filter.DateFrom, 
            filter.DateTo
        );

        // Trả về partial view cho AJAX request
        return PartialView("_List", pagedResult);
      }

      // Trả về view đầy đủ cho request thông thường (không phải AJAX)
      return View();
    }

    // [windsurf]: Hiển thị thông tin chi tiết của bookmark nhãn hiệu
    // [windsurf]: @param listId: ID của bookmark list
    // [windsurf]: @param soDon: Số đơn nhãn hiệu
    // [windsurf]: @returns: View hiển thị thông tin chi tiết bookmark nhãn hiệu
    [Authorize(Policy = "Permission:NhanhieuBookmark.View")]
    public async Task<IActionResult> Details(int listId, string soDon)
    {
      var bookmark = await _nhanhieuBookmarkService.GetNhanhieuBookmarkAsync(listId, soDon);
      if (bookmark == null)
      {
        return NotFound();
      }
      return View(bookmark);
    }
    
    // [windsurf]: API endpoint để lấy thông tin chi tiết bookmark nhãn hiệu dạng DTO
    // [windsurf]: @param listId: ID của bookmark list
    // [windsurf]: @param soDon: Số đơn nhãn hiệu
    // [windsurf]: @returns: Thông tin chi tiết bookmark nhãn hiệu dạng DTO
    [HttpGet]
    [Authorize(Policy = "Permission:NhanhieuBookmark.View")]
    public async Task<IActionResult> GetNhanhieuBookmarkDTO(int listId, string soDon)
    {
      try
      {
        var bookmark = await _nhanhieuBookmarkService.GetNhanhieuBookmarkAsync(listId, soDon);
        if (bookmark == null)
        {
          return NotFound();
        }
        
        // [windsurf]: Chuyển đổi từ entity sang DTO với xử lý null
        var bookmarkDTO = new NhanhieuBookmarkDTO
        {
          ListId = bookmark.ListId,
          SoDon = bookmark.SoDon ?? "",
          TimeCreated = bookmark.TimeCreated,
          
          // [windsurf]: Xử lý null cho các thuộc tính liên quan
          ListName = bookmark.List?.Name ?? "Không có thông tin",
          CreatedBy = bookmark.List?.User != null 
              ? $"{bookmark.List.User.FirstName} {bookmark.List.User.LastName} ({bookmark.List.UserId})" 
              : "Không có thông tin",
          
          // [windsurf]: Thông tin bổ sung về nhãn hiệu (giả định cần lấy từ service khác)
          TenNhanHieu = "Thông tin nhãn hiệu", // Cần lấy từ service khác nếu cần
          NgayNop = null // Cần lấy từ service khác nếu cần
        };
        
        return Ok(bookmarkDTO);
      }
      catch (Exception ex)
      {
        return StatusCode(500, new { message = "Lỗi khi lấy thông tin bookmark: " + ex.Message });
      }
    }
  }
}
