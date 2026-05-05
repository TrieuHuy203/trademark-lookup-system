// [windsurf]: File chứa các extension method để cấu hình endpoint SVG
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace IPS.WebAdmin.Extensions
{
    /// <summary>
    /// [windsurf]: Class chứa các phương thức mở rộng cho việc cấu hình endpoint SVG
    /// </summary>
    public static class SvgEndpointExtensions
    {
        /// <summary>
        /// [windsurf]: Cấu hình endpoint để lấy và tùy chỉnh file SVG
        /// </summary>
        public static void MapSvgEndpoints(this WebApplication app)
        {
            // [windsurf]: Endpoint để lấy và tùy chỉnh file SVG
            app.MapGet("/getsvg/{filename}", (string filename, IMemoryCache cache,
                [FromQuery] int? width,
                [FromQuery] int? height,
                [FromQuery] string? fill,
                [FromQuery] string? stroke,
                [FromQuery] string? strokeWidth,
                [FromQuery] string? strokeLinecap,
                [FromQuery] string? strokeLinejoin,
                [FromQuery] string? className) =>
            {
                // [windsurf]: Kiểm tra bảo mật: Chỉ cho phép tên file hợp lệ (chữ, số, dấu gạch dưới, dấu chấm)
                if (!Regex.IsMatch(filename, @"^[a-zA-Z0-9_\-\.]+$"))
                {
                    return Results.BadRequest("Invalid filename. Only alphanumeric characters, underscores, hyphens, and dots are allowed.");
                }

                try
                {
                    // [windsurf]: Tạo key cho caching dựa trên tên file và các tham số (tham số sẽ làm thay đổi nội dung)
                    string paramHash = $"{width}-{height}-{fill ?? ""}-{stroke ?? ""}-{strokeWidth ?? ""}-{strokeLinecap ?? ""}-{strokeLinejoin ?? ""}-{className ?? ""}";
                    string cacheKey = $"svg_file_content_{filename}_{paramHash}";
                    string filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\css\\tabler\\svg\\outline", filename + ".svg");

                    // [windsurf]: Kiểm tra cache trước khi đọc file
                    if (!cache.TryGetValue(cacheKey, out string fileContent))
                    {
                        // [windsurf]: Nếu không có trong cache, kiểm tra file tồn tại
                        if (!File.Exists(filePath))
                        {
                            return Results.NotFound("File not found.");
                        }

                        // [windsurf]: Đọc nội dung file
                        fileContent = File.ReadAllText(filePath);

                        try
                        {
                            var xmlDoc = XDocument.Parse(fileContent);
                            var svgElement = xmlDoc.Root;

                            if (svgElement != null)
                            {
                                // [windsurf]: Thay thế từng thuộc tính nếu có
                                if (width.HasValue)
                                {
                                    svgElement.SetAttributeValue("width", width.Value);
                                }

                                if (height.HasValue)
                                {
                                    svgElement.SetAttributeValue("height", height.Value);
                                }


                                //svgElement.SetAttributeValue("viewBox", $"0 0 {width.GetValueOrDefault(24)} {height.GetValueOrDefault(24)}");


                                if (!string.IsNullOrEmpty(fill))
                                {
                                    svgElement.SetAttributeValue("fill", fill);
                                }

                                if (!string.IsNullOrEmpty(stroke))
                                {
                                    svgElement.SetAttributeValue("stroke", stroke);
                                }

                                if (!string.IsNullOrEmpty(strokeWidth))
                                {
                                    svgElement.SetAttributeValue("stroke-width", strokeWidth);
                                }

                                if (!string.IsNullOrEmpty(strokeLinecap))
                                {
                                    svgElement.SetAttributeValue("stroke-linecap", strokeLinecap);
                                }

                                if (!string.IsNullOrEmpty(strokeLinejoin))
                                {
                                    svgElement.SetAttributeValue("stroke-linejoin", strokeLinejoin);
                                }

                                if (!string.IsNullOrEmpty(className))
                                {
                                    svgElement.SetAttributeValue("class", className);
                                }

                                // [windsurf]: Cập nhật nội dung file với thẻ svg mới
                                fileContent = xmlDoc.ToString(SaveOptions.DisableFormatting);
                            }
                        }
                        catch (System.Xml.XmlException ex)
                        {
                            // [windsurf]: Ghi log lỗi nếu cần
                            Console.WriteLine($"Lỗi khi xử lý XML: {ex.Message}");

                            // [windsurf]: Sử dụng cách xử lý dự phòng nếu cần
                            // Trong trường hợp này, chúng ta sẽ bỏ qua việc thay đổi thuộc tính nếu XML không hợp lệ
                        }

                        // [windsurf]: Lưu vào cache với thời gian sống 5 phút
                        var cacheOptions = new MemoryCacheEntryOptions
                        {
                            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5),
                            SlidingExpiration = TimeSpan.FromMinutes(2) // [windsurf]: Gia hạn nếu được truy cập trong 2 phút
                        };
                        cache.Set(cacheKey, fileContent, cacheOptions);
                    }

                    // [windsurf]: Trả về nội dung file dưới dạng hình ảnh SVG
                    return Results.Content(fileContent, contentType: "image/svg+xml");
                }
                catch (UnauthorizedAccessException)
                {
                    return Results.Forbid();
                }
                catch (Exception ex)
                {
                    return Results.Problem($"Error: {ex.Message}");
                }
            }).AllowAnonymous().RequireCors("AllowAll");
        }
    }
}
