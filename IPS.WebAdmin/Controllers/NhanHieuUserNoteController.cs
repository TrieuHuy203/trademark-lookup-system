using IPS.BusinessService.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Threading.Tasks;
using IPS.WebAdmin.Models;
using IPS.WebAdmin.DTOs;

namespace IPS.WebAdmin.Controllers
{
  public class NhanHieuUserNoteController : Controller
  {
    private readonly NhanHieuUserNoteService _nhanHieuUserNoteService;
    
    /// <summary>
    /// Khởi tạo controller với service
    /// </summary>
    /// <param name="nhanHieuUserNoteService">Service xử lý nghiệp vụ ghi chú người dùng về nhãn hiệu</param>
    public NhanHieuUserNoteController(NhanHieuUserNoteService nhanHieuUserNoteService)
    {
      _nhanHieuUserNoteService = nhanHieuUserNoteService;
    }

    /// <summary>
    /// Hiển thị danh sách ghi chú người dùng về nhãn hiệu có phân trang và tìm kiếm
    /// </summary>
    /// <param name="filter">Bộ lọc tìm kiếm</param>
    /// <returns>View hiển thị danh sách ghi chú người dùng về nhãn hiệu có phân trang và lọc theo các tiêu chí</returns>
    [Authorize(Policy = "Permission:NhanHieuUserNote.View")]
    public async Task<IActionResult> Search(NhanHieuUserNoteSearchFilter filter)
    {
      // cursor: Kiểm tra nếu là AJAX request
      if (Request.Method == "GET" && Request.Headers["X-Requested-With"] == "XMLHttpRequest")
      {
        // cursor: Lấy dữ liệu ghi chú người dùng về nhãn hiệu có phân trang và tìm kiếm
        var pagedResult = await _nhanHieuUserNoteService.GetPagedNhanHieuUserNotesAsync(
            filter.PageIndex, 
            filter.PageSize, 
            filter.UserId, 
            filter.NhanHieuSoDon,
            filter.AutoNumber,
            filter.DateFrom, 
            filter.DateTo);

        // cursor: Trả về partial view cho AJAX request
        return PartialView("_List", pagedResult);
      }

      // cursor: Trả về view đầy đủ cho request thông thường (không phải AJAX)
      return View();
    }

    /// <summary>
    /// Hiển thị thông tin chi tiết của ghi chú người dùng về nhãn hiệu
    /// </summary>
    /// <param name="userId">ID của người dùng</param>
    /// <param name="nhanHieuSoDon">Số đơn nhãn hiệu</param>
    /// <param name="autoNumber">Số tự tăng</param>
    /// <returns>View hiển thị thông tin chi tiết ghi chú người dùng về nhãn hiệu</returns>
    [Authorize(Policy = "Permission:NhanHieuUserNote.View")]
    public async Task<IActionResult> Details(int userId, string nhanHieuSoDon, long autoNumber)
    {
      var nhanHieuUserNote = await _nhanHieuUserNoteService.GetNhanHieuUserNoteByKeysAsync(userId, nhanHieuSoDon, autoNumber);
      if (nhanHieuUserNote == null)
      {
        return NotFound();
      }
      return View(nhanHieuUserNote);
    }
    
    /// <summary>
    /// [windsurf]: API endpoint để lấy thông tin chi tiết ghi chú người dùng về nhãn hiệu dạng DTO
    /// </summary>
    /// <param name="userId">ID của người dùng</param>
    /// <param name="nhanHieuSoDon">Số đơn nhãn hiệu</param>
    /// <param name="autoNumber">Số tự tăng</param>
    /// <returns>Thông tin chi tiết ghi chú người dùng về nhãn hiệu dạng DTO</returns>
    [HttpGet]
    [Authorize(Policy = "Permission:NhanHieuUserNote.View")]
    public async Task<IActionResult> GetNhanHieuUserNoteDTO(int userId, string nhanHieuSoDon, long autoNumber)
    {
      try 
      {
        var note = await _nhanHieuUserNoteService.GetNhanHieuUserNoteByKeysAsync(userId, nhanHieuSoDon, autoNumber);
        if (note == null)
        {
          return NotFound();
        }
        
        // [windsurf]: Chuyển đổi từ entity sang DTO
        var noteDTO = new NhanHieuUserNoteDTO
        {
          UserId = note.UserId,
          UserEmail = note.User?.Email ?? "Không có thông tin",
          UserFullName = note.User != null ? 
              $"{note.User.FirstName} {note.User.LastName}".Trim() : 
              "Không có thông tin",
          NhanHieuSoDon = note.NhanHieuSoDon,
          AutoNumber = note.AutoNumber,
          NoteTextJsonArray = note.NoteTextJsonArray ?? "[]",
          TimeCreated = note.TimeCreated,
          TimeUpdated = note.TimeUpdated
        };
        
        return Ok(noteDTO);
      }
      catch (Exception ex)
      {
        return StatusCode(500, new { message = "Lỗi khi lấy thông tin ghi chú người dùng về nhãn hiệu: " + ex.Message });
      }
    }
  }
}