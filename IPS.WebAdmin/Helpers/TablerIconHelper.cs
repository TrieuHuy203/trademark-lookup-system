using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace IPS.WebAdmin.Helpers
{
    // [windsurf]: Helper class để hiển thị Tabler Icons dưới dạng SVG
    public static class TablerIconHelper
    {
        // [windsurf]: Dictionary lưu trữ nội dung SVG của các icon phổ biến
        private static readonly Dictionary<string, string> _iconSvgs = new Dictionary<string, string>
        {
            // Các icon phổ biến trong menu
            ["smart-home"] = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"24\" height=\"24\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\" stroke-linecap=\"round\" stroke-linejoin=\"round\"><path stroke=\"none\" d=\"M0 0h24v24H0z\" fill=\"none\"/><path d=\"M19 8.71l-5.333 -4.148a2.666 2.666 0 0 0 -3.274 0l-5.334 4.148a2.665 2.665 0 0 0 -1.029 2.105v7.2a2 2 0 0 0 2 2h12a2 2 0 0 0 2 -2v-7.2c0 -.823 -.38 -1.6 -1.03 -2.105\" /><path d=\"M16 15c-2.21 1.333 -5.792 1.333 -8 0\" /></svg>",
            
            ["user-circle"] = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"24\" height=\"24\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\" stroke-linecap=\"round\" stroke-linejoin=\"round\"><path stroke=\"none\" d=\"M0 0h24v24H0z\" fill=\"none\"/><path d=\"M12 12m-9 0a9 9 0 1 0 18 0a9 9 0 1 0 -18 0\" /><path d=\"M12 10m-3 0a3 3 0 1 0 6 0a3 3 0 1 0 -6 0\" /><path d=\"M6.168 18.849a4 4 0 0 1 3.832 -2.849h4a4 4 0 0 1 3.834 2.855\" /></svg>",
            
            ["file-text"] = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"24\" height=\"24\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\" stroke-linecap=\"round\" stroke-linejoin=\"round\"><path stroke=\"none\" d=\"M0 0h24v24H0z\" fill=\"none\"/><path d=\"M14 3v4a1 1 0 0 0 1 1h4\" /><path d=\"M17 21h-10a2 2 0 0 1 -2 -2v-14a2 2 0 0 1 2 -2h7l5 5v11a2 2 0 0 1 -2 2z\" /><path d=\"M9 9l1 0\" /><path d=\"M9 13l6 0\" /><path d=\"M9 17l6 0\" /></svg>",
            
            ["package"] = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"24\" height=\"24\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\" stroke-linecap=\"round\" stroke-linejoin=\"round\"><path stroke=\"none\" d=\"M0 0h24v24H0z\" fill=\"none\"/><path d=\"M12 3l8 4.5l0 9l-8 4.5l-8 -4.5l0 -9l8 -4.5\" /><path d=\"M12 12l8 -4.5\" /><path d=\"M12 12l0 9\" /><path d=\"M12 12l-8 -4.5\" /><path d=\"M16 5.25l-8 4.5\" /></svg>",
            
            ["clipboard-list"] = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"24\" height=\"24\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\" stroke-linecap=\"round\" stroke-linejoin=\"round\"><path stroke=\"none\" d=\"M0 0h24v24H0z\" fill=\"none\"/><path d=\"M9 5h-2a2 2 0 0 0 -2 2v12a2 2 0 0 0 2 2h10a2 2 0 0 0 2 -2v-12a2 2 0 0 0 -2 -2h-2\" /><path d=\"M9 3m0 2a2 2 0 0 1 2 -2h2a2 2 0 0 1 2 2v0a2 2 0 0 1 -2 2h-2a2 2 0 0 1 -2 -2z\" /><path d=\"M9 12l.01 0\" /><path d=\"M13 12l2 0\" /><path d=\"M9 16l.01 0\" /><path d=\"M13 16l2 0\" /></svg>",
            
            ["receipt"] = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"24\" height=\"24\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\" stroke-linecap=\"round\" stroke-linejoin=\"round\"><path stroke=\"none\" d=\"M0 0h24v24H0z\" fill=\"none\"/><path d=\"M5 21v-16a2 2 0 0 1 2 -2h10a2 2 0 0 1 2 2v16l-3 -2l-2 2l-2 -2l-2 2l-2 -2l-3 2\" /><path d=\"M14 8h-2.5a1.5 1.5 0 0 0 0 3h1a1.5 1.5 0 0 1 0 3h-2.5m2 0v1.5m0 -9v1.5\" /></svg>",
            
            ["ticket"] = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"24\" height=\"24\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\" stroke-linecap=\"round\" stroke-linejoin=\"round\"><path stroke=\"none\" d=\"M0 0h24v24H0z\" fill=\"none\"/><path d=\"M15 5l0 2\" /><path d=\"M15 11l0 2\" /><path d=\"M15 17l0 2\" /><path d=\"M5 5h14a2 2 0 0 1 2 2v3a2 2 0 0 0 0 4v3a2 2 0 0 1 -2 2h-14a2 2 0 0 1 -2 -2v-3a2 2 0 0 0 0 -4v-3a2 2 0 0 1 2 -2\" /></svg>",
            
            ["activity"] = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"24\" height=\"24\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\" stroke-linecap=\"round\" stroke-linejoin=\"round\"><path stroke=\"none\" d=\"M0 0h24v24H0z\" fill=\"none\"/><path d=\"M3 12h4l3 8l4 -16l3 8h4\" /></svg>",
            
            ["search"] = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"24\" height=\"24\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\" stroke-linecap=\"round\" stroke-linejoin=\"round\"><path stroke=\"none\" d=\"M0 0h24v24H0z\" fill=\"none\"/><path d=\"M10 10m-7 0a7 7 0 1 0 14 0a7 7 0 1 0 -14 0\" /><path d=\"M21 21l-6 -6\" /></svg>",
            
            ["bookmark"] = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"24\" height=\"24\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\" stroke-linecap=\"round\" stroke-linejoin=\"round\"><path stroke=\"none\" d=\"M0 0h24v24H0z\" fill=\"none\"/><path d=\"M18 7v14l-6 -4l-6 4v-14a4 4 0 0 1 4 -4h4a4 4 0 0 1 4 4z\" /></svg>",
            
            ["list"] = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"24\" height=\"24\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\" stroke-linecap=\"round\" stroke-linejoin=\"round\"><path stroke=\"none\" d=\"M0 0h24v24H0z\" fill=\"none\"/><path d=\"M9 6l11 0\" /><path d=\"M9 12l11 0\" /><path d=\"M9 18l11 0\" /><path d=\"M5 6l0 .01\" /><path d=\"M5 12l0 .01\" /><path d=\"M5 18l0 .01\" /></svg>",
            
            ["bookmark-filled"] = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"24\" height=\"24\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\" stroke-linecap=\"round\" stroke-linejoin=\"round\"><path stroke=\"none\" d=\"M0 0h24v24H0z\" fill=\"none\"/><path d=\"M15 3a3 3 0 0 1 2.995 2.824l.005 .176v14a1 1 0 0 1 -1.413 .911l-.093 -.055l-4.487 -2.691l-4.492 2.691a1 1 0 0 1 -1.5 -.831l-.007 -.025v-14a3 3 0 0 1 2.824 -2.995l.176 -.005h6z\" fill=\"currentColor\" /></svg>",
            
            // Navbar và các icon khác
            ["x"] = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"24\" height=\"24\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\" stroke-linecap=\"round\" stroke-linejoin=\"round\"><path stroke=\"none\" d=\"M0 0h24v24H0z\" fill=\"none\"/><path d=\"M18 6l-12 12\" /><path d=\"M6 6l12 12\" /></svg>",
            
            ["menu-2"] = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"24\" height=\"24\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\" stroke-linecap=\"round\" stroke-linejoin=\"round\"><path stroke=\"none\" d=\"M0 0h24v24H0z\" fill=\"none\"/><path d=\"M4 6l16 0\" /><path d=\"M4 12l16 0\" /><path d=\"M4 18l16 0\" /></svg>",
            
            ["sun"] = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"24\" height=\"24\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\" stroke-linecap=\"round\" stroke-linejoin=\"round\"><path stroke=\"none\" d=\"M0 0h24v24H0z\" fill=\"none\"/><path d=\"M12 12m-4 0a4 4 0 1 0 8 0a4 4 0 0 0 -8 0\" /><path d=\"M3 12h1m8 -9v1m8 8h1m-9 8v1m-6.4 -15.4l.7 .7m12.1 -.7l-.7 .7m0 11.4l.7 .7m-12.1 -.7l-.7 .7\" /></svg>",
            
            ["moon-stars"] = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"24\" height=\"24\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\" stroke-linecap=\"round\" stroke-linejoin=\"round\"><path stroke=\"none\" d=\"M0 0h24v24H0z\" fill=\"none\"/><path d=\"M12 3c.132 0 .263 0 .393 0a7.5 7.5 0 0 0 7.92 12.446a9 9 0 1 1 -8.313 -12.454z\" /><path d=\"M17 4a2 2 0 0 0 2 2a2 2 0 0 0 -2 2a2 2 0 0 0 -2 -2a2 2 0 0 0 2 -2\" /><path d=\"M19 11h2m-1 -1v2\" /></svg>",
            
            ["device-desktop-analytics"] = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"24\" height=\"24\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\" stroke-linecap=\"round\" stroke-linejoin=\"round\"><path stroke=\"none\" d=\"M0 0h24v24H0z\" fill=\"none\"/><path d=\"M3 4m0 1a1 1 0 0 1 1 -1h16a1 1 0 0 1 1 1v10a1 1 0 0 1 -1 1h-16a1 1 0 0 1 -1 -1z\" /><path d=\"M7 20h10\" /><path d=\"M9 16v4\" /><path d=\"M15 16v4\" /><path d=\"M9 12v-4\" /><path d=\"M12 12v-1\" /><path d=\"M15 12v-2\" /><path d=\"M12 12v-1\" /></svg>",
            
            ["user"] = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"24\" height=\"24\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\" stroke-linecap=\"round\" stroke-linejoin=\"round\"><path stroke=\"none\" d=\"M0 0h24v24H0z\" fill=\"none\"/><path d=\"M8 7a4 4 0 1 0 8 0a4 4 0 0 0 -8 0\" /><path d=\"M6 21v-2a4 4 0 0 1 4 -4h4a4 4 0 0 1 4 4v2\" /></svg>",
            
            ["settings"] = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"24\" height=\"24\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\" stroke-linecap=\"round\" stroke-linejoin=\"round\"><path stroke=\"none\" d=\"M0 0h24v24H0z\" fill=\"none\"/><path d=\"M10.325 4.317c.426 -1.756 2.924 -1.756 3.35 0a1.724 1.724 0 0 0 2.573 1.066c1.543 -.94 3.31 .826 2.37 2.37a1.724 1.724 0 0 0 1.065 2.572c.04 .367 .061 .737 .061 1.11c0 5.523 -4.477 10 -10 10s-10 -4.477 -10 -10s4.477 -10 10 -10z\" fill=\"currentColor\" /><path d=\"M9 12a3 3 0 1 0 6 0a3 3 0 0 0 -6 0\" /></svg>",
            
            ["logout"] = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"24\" height=\"24\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\" stroke-linecap=\"round\" stroke-linejoin=\"round\"><path stroke=\"none\" d=\"M0 0h24v24H0z\" fill=\"none\"/><path d=\"M14 8v-2a2 2 0 0 0 -2 -2h-7a2 2 0 0 0 -2 2v12a2 2 0 0 0 2 2h7a2 2 0 0 0 2 -2v-2\" /><path d=\"M9 12h12l-3 -3\" /><path d=\"M18 15l3 -3\" /></svg>",
            
            ["brand-google"] = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"24\" height=\"24\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\" stroke-linecap=\"round\" stroke-linejoin=\"round\"><path stroke=\"none\" d=\"M0 0h24v24H0z\" fill=\"none\"/><path d=\"M12 2a9.96 9.96 0 0 1 6.29 2.226a1 1 0 0 1 .04 1.52l-1.51 1.362a1 1 0 0 1 -1.265 .06a6 6 0 1 0 2.103 6.836l.001 -.004h-3.66a1 1 0 0 1 -.992 -.883l-.007 -.117v-2a1 1 0 0 1 1 -1h6.945a1 1 0 0 1 .994 .89c.04 .367 .061 .737 .061 1.11c0 5.523 -4.477 10 -10 10s-10 -4.477 -10 -10s4.477 -10 10 -10z\" /></svg>"
        };
        
        // [windsurf]: Phương thức mở rộng cơ bản để hiển thị icon với kích thước mặc định
        public static IHtmlContent TablerIcon(this IHtmlHelper htmlHelper, string iconName, string cssClass = "", string width = "", string height = "")
        {
            return RenderSvgIcon(iconName, cssClass, width, height, "");
        }

        // [windsurf]: Phương thức mở rộng cho phép tùy chỉnh thêm style
        public static IHtmlContent TablerIconWithStyle(this IHtmlHelper htmlHelper, string iconName, string cssClass = "", string style = "", string width = "", string height = "")
        {
            return RenderSvgIcon(iconName, cssClass, width, height, style);
        }

        // [windsurf]: Phương thức mở rộng để hiển thị icon menu
        public static IHtmlContent TablerMenuIcon(this IHtmlHelper htmlHelper, string iconName, string cssClass = "menu-icon", string width = "", string height = "")
        {
            return RenderSvgIcon(iconName, cssClass, width, height, "");
        }

        // [windsurf]: Phương thức chuyển đổi từ tên CSS class sang tên icon
        private static string GetSvgNameFromCssClass(string iconName)
        {
            // Nếu iconName đã là tên icon (không có tiền tố ti ti-) thì trả về
            if (!iconName.StartsWith("ti ti-"))
            {
                return iconName;
            }

            // Loại bỏ tiền tố "ti ti-" để lấy tên icon
            return iconName.Replace("ti ti-", "");
        }

        // [windsurf]: Phương thức lấy nội dung SVG và trả về IHtmlContent
        private static IHtmlContent RenderSvgIcon(string iconName, string cssClass, string width, string height, string style)
        {
            try
            {
                string svgName = GetSvgNameFromCssClass(iconName);
                string svgContent = string.Empty;
                
                // Lấy nội dung SVG từ dictionary nếu có
                if (_iconSvgs.TryGetValue(svgName, out string? foundSvg) && foundSvg != null)
                {
                    svgContent = foundSvg;
                    
                    // Thêm các thuộc tính vào SVG bằng cách đục lỗ chính trên SVG gốc
                    if (!string.IsNullOrEmpty(width) || !string.IsNullOrEmpty(height) || 
                        !string.IsNullOrEmpty(cssClass) || !string.IsNullOrEmpty(style))
                    {
                        svgContent = ModifySvgAttributes(svgContent, width, height, cssClass, style);
                    }
                    
                    return new HtmlString(svgContent);
                }
                
                // Nếu không tìm thấy icon, trả về icon mặc định hoặc thông báo lỗi
                return new HtmlString($"<span>Icon {iconName} not found</span>");
            }
            catch (Exception ex)
            {
                return new HtmlString($"<span>Error loading icon: {ex.Message}</span>");
            }
        }

        // [windsurf]: Phương thức sửa các thuộc tính trên SVG gốc, giữ nguyên giá trị mặc định nếu không cung cấp
        private static string ModifySvgAttributes(string svgContent, string width, string height, string cssClass, string style)
        {
            // Khái báo regex pattern để tìm thẻ svg mở đầu và các thuộc tính
            Regex svgTagRegex = new Regex(@"<svg([^>]*)");
            Match svgMatch = svgTagRegex.Match(svgContent);
            
            if (!svgMatch.Success)
                return svgContent;
                
            string svgTag = svgMatch.Groups[0].Value;
            string svgAttributes = svgMatch.Groups[1].Value;
            
            // Xử lý width nếu có
            if (!string.IsNullOrEmpty(width))
            {
                // Thay thế width cũ nếu có hoặc thêm mới nếu chưa có
                Regex widthRegex = new Regex(@"width=""([^""]*)""");
                if (widthRegex.IsMatch(svgAttributes))
                {
                    svgAttributes = widthRegex.Replace(svgAttributes, $"width=\"{width}\"");
                }
                else
                {
                    svgAttributes += $" width=\"{width}\"";
                }
            }
            
            // Xử lý height nếu có
            if (!string.IsNullOrEmpty(height))
            {
                // Thay thế height cũ nếu có hoặc thêm mới nếu chưa có
                Regex heightRegex = new Regex(@"height=""([^""]*)""");
                if (heightRegex.IsMatch(svgAttributes))
                {
                    svgAttributes = heightRegex.Replace(svgAttributes, $"height=\"{height}\"");
                }
                else
                {
                    svgAttributes += $" height=\"{height}\"";
                }
            }
            
            // Xử lý class nếu có
            if (!string.IsNullOrEmpty(cssClass))
            {
                // Tìm class hiện có và thêm class mới vào
                Regex classRegex = new Regex(@"class=""([^""]*)""");
                Match classMatch = classRegex.Match(svgAttributes);
                
                if (classMatch.Success)
                {
                    string existingClasses = classMatch.Groups[1].Value;
                    svgAttributes = classRegex.Replace(svgAttributes, $"class=\"{existingClasses} {cssClass}\"");
                }
                else
                {
                    svgAttributes += $" class=\"{cssClass}\"";
                }
            }
            
            // Xử lý style nếu có
            if (!string.IsNullOrEmpty(style))
            {
                // Tìm style hiện có và thêm style mới vào
                Regex styleRegex = new Regex(@"style=""([^""]*)""");
                Match styleMatch = styleRegex.Match(svgAttributes);
                
                if (styleMatch.Success)
                {
                    string existingStyle = styleMatch.Groups[1].Value;
                    svgAttributes = styleRegex.Replace(svgAttributes, $"style=\"{existingStyle} {style}\"");
                }
                else
                {
                    svgAttributes += $" style=\"{style}\"";
                }
            }
            
            // Tạo thẻ SVG mới với các thuộc tính đã cập nhật
            string newSvgTag = $"<svg{svgAttributes}";
            
            // Thay thế thẻ SVG cũ bằng thẻ mới trong chuỗi gốc
            return svgContent.Replace(svgTag, newSvgTag);
        }
    }
}
