using IPS.DomainEntities.Common;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Routing;
using System.Collections.Generic;
using System.Linq;

namespace IPS.WebAdmin.Extensions
{
  /// <summary>
  /// Các phương thức mở rộng cho HtmlHelper
  /// </summary>
  public static class HtmlHelperExtensions
  {
    /// <summary>
    /// Hiển thị pager cho kết quả phân trang
    /// </summary>
    /// <typeparam name="T">Kiểu dữ liệu của danh sách</typeparam>
    /// <param name="html">HtmlHelper</param>
    /// <param name="pagedResult">Kết quả phân trang</param>
    /// <returns>IHtmlContent chứa phần hiển thị pager</returns>
    public static IHtmlContent Pager(this IHtmlHelper html, PagedResult pagedResult)
    {
      // Render partial view
      return html.Partial("_Pager", pagedResult);
    }
  }
}
