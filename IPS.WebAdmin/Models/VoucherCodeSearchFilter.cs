using System;
using IPS.DomainEntities.Common;

namespace IPS.WebAdmin.Models
{
    /// <summary>
    /// Model chứa các tiêu chí tìm kiếm cho mã voucher
    /// </summary>
    public class VoucherCodeSearchFilter : SearchFilter
    {
        /// <summary>
        /// ID mã voucher cần tìm
        /// </summary>
        public int? Id { get; set; }

        /// <summary>
        /// Mã code của voucher cần tìm
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// Loại giảm giá cần tìm (1: Giảm theo %, 2: Giảm theo số tiền)
        /// </summary>
        public byte? DiscountType { get; set; }

        /// <summary>
        /// Trạng thái mã voucher cần tìm
        /// </summary>
        public byte? Status { get; set; }

        /// <summary>
        /// Ngày bắt đầu từ
        /// </summary>
        public DateTime? StartDateFrom { get; set; }

        /// <summary>
        /// Ngày bắt đầu đến
        /// </summary>
        public DateTime? StartDateTo { get; set; }

        /// <summary>
        /// Ngày kết thúc từ
        /// </summary>
        public DateTime? EndDateFrom { get; set; }

        /// <summary>
        /// Ngày kết thúc đến
        /// </summary>
        public DateTime? EndDateTo { get; set; }
    }
} 