using System;

namespace IPS.WebAdmin.Models
{
    /// <summary>
    /// [cursor]: DTO cho thông tin đăng ký gói dịch vụ người dùng
    /// </summary>
    public class UserSubscriptionDto
    {
        /// <summary>
        /// ID đăng ký
        /// </summary>
        public long Id { get; set; }
        
        /// <summary>
        /// ID người dùng
        /// </summary>
        public long UserId { get; set; }
        
        /// <summary>
        /// ID gói dịch vụ
        /// </summary>
        public int PackageId { get; set; }
        
        /// <summary>
        /// Loại gói dịch vụ
        /// </summary>
        public byte Type { get; set; }
        
        /// <summary>
        /// Tên loại gói dịch vụ
        /// </summary>
        public string TypeName { get; set; }
        
        /// <summary>
        /// Trạng thái đăng ký
        /// </summary>
        public byte Status { get; set; }
        
        /// <summary>
        /// Tên trạng thái đăng ký
        /// </summary>
        public string StatusName { get; set; }
        
        /// <summary>
        /// Class CSS cho badge trạng thái
        /// </summary>
        public string StatusBadgeClass { get; set; }
        
        /// <summary>
        /// Số lượng người dùng được chia sẻ
        /// </summary>
        public int NumberOfSharedUsers { get; set; }
        
        /// <summary>
        /// Ngày bắt đầu
        /// </summary>
        public DateTime? StartDate { get; set; }
        
        /// <summary>
        /// Ngày kết thúc
        /// </summary>
        public DateTime? EndDate { get; set; }
        
        /// <summary>
        /// Ngày tạo
        /// </summary>
        public DateTime TimeCreated { get; set; }
        
        /// <summary>
        /// Ngày kích hoạt
        /// </summary>
        public DateTime? TimeActived { get; set; }
        
        /// <summary>
        /// Ngày thanh toán
        /// </summary>
        public DateTime? TimePayment { get; set; }
        
        /// <summary>
        /// Ngày hủy
        /// </summary>
        public DateTime? TimeCancelled { get; set; }
        
        /// <summary>
        /// Số tiền gốc
        /// </summary>
        public decimal TotalAmountOriginal { get; set; }
        
        /// <summary>
        /// Số tiền giảm giá
        /// </summary>
        public decimal? DiscountAmount { get; set; }
        
        /// <summary>
        /// ID mã giảm giá
        /// </summary>
        public long? VoucherCodeId { get; set; }
        
        /// <summary>
        /// Số tiền giảm giá từ voucher
        /// </summary>
        public decimal? VoucherDiscountAmount { get; set; }
        
        /// <summary>
        /// Tổng số tiền thanh toán
        /// </summary>
        public decimal TotalAmount { get; set; }
        
        /// <summary>
        /// Mã tham chiếu thanh toán
        /// </summary>
        public string PaymentRefId { get; set; }
        
        /// <summary>
        /// Lịch sử hoạt động
        /// </summary>
        public string HistoryLogs { get; set; }
        
        /// <summary>
        /// Thông tin người dùng
        /// </summary>
        public UserInfoDto User { get; set; }
    }
    
    /// <summary>
    /// [cursor]: DTO cho thông tin người dùng
    /// </summary>
    public class UserInfoDto
    {
        /// <summary>
        /// ID người dùng
        /// </summary>
        public long Id { get; set; }
        
        /// <summary>
        /// Họ
        /// </summary>
        public string LastName { get; set; }
        
        /// <summary>
        /// Tên
        /// </summary>
        public string FirstName { get; set; }
        
        /// <summary>
        /// Email
        /// </summary>
        public string Email { get; set; }
    }
} 