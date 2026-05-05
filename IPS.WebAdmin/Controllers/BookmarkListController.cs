using IPS.BusinessService.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Threading.Tasks;
using IPS.WebAdmin.Models;
using IPS.WebAdmin.DTOs;

namespace IPS.WebAdmin.Controllers
{
  public class BookmarkListController : Controller
  {
    private readonly BookmarkListService _bookmarkListService;
    
    /// <summary>
    /// // [windsurf]: Khởi tạo controller với service
    /// </summary>
    /// <param name="bookmarkListService">Service xử lý nghiệp vụ danh sách bookmark</param>
    public BookmarkListController(BookmarkListService bookmarkListService)
    {
      _bookmarkListService = bookmarkListService;
    }

    /// <summary>
    /// // [windsurf]: Hiển thị danh sách bookmark có phân trang và tìm kiếm
    /// </summary>
    /// <param name="filter">Bộ lọc tìm kiếm</param>
    /// <returns>View hiển thị danh sách bookmark có phân trang và lọc theo các tiêu chí</returns>
    [Authorize(Policy = "Permission:BookmarkList.View")]
    public async Task<IActionResult> Search(BookmarkListSearchFilter filter)
    {
      // [windsurf]: Kiểm tra nếu là AJAX request
      if (Request.Method == "GET" && Request.Headers["X-Requested-With"] == "XMLHttpRequest")
      {
        // [windsurf]: Lấy dữ liệu danh sách bookmark có phân trang và tìm kiếm
        var pagedResult = await _bookmarkListService.GetPagedBookmarkListsAsync(
          filter.PageIndex, 
          filter.PageSize, 
          filter.ID, 
          filter.Name, 
          filter.UserId, 
          filter.Status, 
          filter.Type, 
          filter.DateFrom, 
          filter.DateTo);

        // [windsurf]: Trả về partial view cho AJAX request
        return PartialView("_List", pagedResult);
      }

      // [windsurf]: Trả về view đầy đủ cho request thông thường (không phải AJAX)
      return View();
    }

    /// <summary>
    /// // [windsurf]: Hiển thị thông tin chi tiết của danh sách bookmark
    /// </summary>
    /// <param name="id">ID của danh sách bookmark</param>
    /// <returns>View hiển thị thông tin chi tiết danh sách bookmark</returns>
    [Authorize(Policy = "Permission:BookmarkList.View")]
    public async Task<IActionResult> Details(int id)
    {
      var bookmarkList = await _bookmarkListService.GetBookmarkListByIdAsync(id);
      if (bookmarkList == null)
      {
        return NotFound();
      }
      return View(bookmarkList);
    }
    
    /// <summary>
    /// // [windsurf]: API endpoint để lấy thông tin chi tiết danh sách bookmark dạng DTO
    /// </summary>
    /// <param name="id">ID của danh sách bookmark</param>
    /// <returns>Thông tin chi tiết danh sách bookmark dạng DTO</returns>
    [HttpGet]
    [Authorize(Policy = "Permission:BookmarkList.View")]
    public async Task<IActionResult> GetBookmarkListDTO(int id)
    {
      try 
      {
        var bookmarkList = await _bookmarkListService.GetBookmarkListByIdAsync(id);
        if (bookmarkList == null)
        {
          return NotFound();
        }
        
        // [windsurf]: Chuyển đổi từ entity sang DTO
        var bookmarkListDTO = new BookmarkListDTO
        {
          Id = bookmarkList.Id,
          Name = bookmarkList.Name,
          UserId = bookmarkList.UserId,
          UserEmail = bookmarkList.User?.Email ?? "Không có thông tin",
          TimeCreated = bookmarkList.TimeCreated,
          Status = bookmarkList.Status,
          Type = bookmarkList.Type,
          BookmarkCount = bookmarkList.NhanhieuBookmarks?.Count ?? 0
        };
        
        return Ok(bookmarkListDTO);
      }
      catch (Exception ex)
      {
        return StatusCode(500, new { message = "Lỗi khi lấy thông tin danh sách bookmark: " + ex.Message });
      }
    }
  }
}