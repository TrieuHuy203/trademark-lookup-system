using System;

namespace IPS.WebAdmin.Models
{
    /// <summary>
    /// Model chứa các tiêu chí tìm kiếm giao dịch người dùng
    /// </summary>
    public class UserTransactionSearchFilter
    {
        /// <summary>
        /// Chỉ số trang hiện tại, mặc định là 1
        /// </summary>
        public int PageIndex { get; set; } = 1;

        /// <summary>
        /// Số lượng bản ghi trên một trang, mặc định là 10
        /// </summary>
        public int PageSize { get; set; } = 10;

        /// <summary>
        /// ID giao dịch cần tìm
        /// </summary>
        public long? Id { get; set; }

        /// <summary>
        /// ID người dùng cần tìm
        /// </summary>
        public int? UserId { get; set; }

        /// <summary>
        /// Loại giao dịch cần tìm
        /// </summary>
        public byte? Type { get; set; }

        /// <summary>
        /// Thời gian bắt đầu tìm kiếm
        /// </summary>
        public DateTime? DateFrom { get; set; }

        /// <summary>
        /// Thời gian kết thúc tìm kiếm
        /// </summary>
        public DateTime? DateTo { get; set; }
    }
} 