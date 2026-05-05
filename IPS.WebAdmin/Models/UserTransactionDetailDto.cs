using System;

namespace IPS.WebAdmin.Models
{
    /// <summary>
    /// // [windsurf]: DTO chứa thông tin chi tiết giao dịch người dùng để hiển thị trên client
    /// </summary>
    public class UserTransactionDetailDto
    {
        /// <summary>
        /// // [windsurf]: Mã giao dịch
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// // [windsurf]: Mã người dùng
        /// </summary>
        public long UserId { get; set; }

        /// <summary>
        /// // [windsurf]: Thời gian tạo giao dịch
        /// </summary>
        public DateTime TimeCreated { get; set; }

        /// <summary>
        /// // [windsurf]: Loại giao dịch (1: Nạp tiền, 2: Trừ tiền)
        /// </summary>
        public byte Type { get; set; }

        /// <summary>
        /// // [windsurf]: Tên loại giao dịch đã được định dạng
        /// </summary>
        public string TypeName { get; set; }

        /// <summary>
        /// // [windsurf]: Class CSS cho badge hiển thị loại giao dịch
        /// </summary>
        public string TypeBadgeClass { get; set; }

        /// <summary>
        /// // [windsurf]: Số tiền giao dịch
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// // [windsurf]: Số tiền giao dịch đã được định dạng
        /// </summary>
        public string FormattedAmount { get; set; }

        /// <summary>
        /// // [windsurf]: Số dư tài khoản trước giao dịch
        /// </summary>
        public decimal AmountBefore { get; set; }

        /// <summary>
        /// // [windsurf]: Số dư tài khoản trước giao dịch đã được định dạng
        /// </summary>
        public string FormattedAmountBefore { get; set; }

        /// <summary>
        /// // [windsurf]: Số dư tài khoản sau giao dịch
        /// </summary>
        public decimal AmountAfter { get; set; }

        /// <summary>
        /// // [windsurf]: Số dư tài khoản sau giao dịch đã được định dạng
        /// </summary>
        public string FormattedAmountAfter { get; set; }

        /// <summary>
        /// // [windsurf]: Mã tham chiếu
        /// </summary>
        public string RefId { get; set; }

        /// <summary>
        /// // [windsurf]: Dữ liệu bổ sung
        /// </summary>
        public string ExtraData { get; set; }
    }
}
