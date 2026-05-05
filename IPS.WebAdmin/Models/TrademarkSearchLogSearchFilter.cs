using System;

namespace IPS.WebAdmin.Models
{
    /// <summary>
    /// // windsurf: Model cho bộ lọc tìm kiếm log tìm kiếm nhãn hiệu
    /// </summary>
    public class TrademarkSearchLogSearchFilter
    {
        /// <summary>
        /// // windsurf: Số trang hiện tại
        /// </summary>
        public int PageIndex { get; set; } = 1;

        /// <summary>
        /// // windsurf: Số bản ghi trên một trang
        /// </summary>
        public int PageSize { get; set; } = 20;

        /// <summary>
        /// // windsurf: ID của log tìm kiếm nhãn hiệu
        /// </summary>
        public long? ID { get; set; }

        /// <summary>
        /// // windsurf: Từ khóa tìm kiếm
        /// </summary>
        public string? SearchQuery { get; set; }

        /// <summary>
        /// // windsurf: Địa chỉ IP người dùng
        /// </summary>
        public string? IP { get; set; }

        /// <summary>
        /// // windsurf: Ngày tạo từ
        /// </summary>
        public DateTime? DateFrom { get; set; }

        /// <summary>
        /// // windsurf: Ngày tạo đến
        /// </summary>
        public DateTime? DateTo { get; set; }
    }
}
