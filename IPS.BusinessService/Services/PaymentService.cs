using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using IPS.DomainEntities;
using IPS.DomainEntities.SHTT;
using Microsoft.EntityFrameworkCore;

namespace IPS.BusinessService.Services
{
    /// <summary>
    /// Service xử lý thanh toán gói dịch vụ
    /// </summary>
    public class PaymentService
    {
        private readonly ShttContext _context;
        private readonly AdminActivityLogService _adminActivityLogService;

        public PaymentService(ShttContext context, AdminActivityLogService adminActivityLogService)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _adminActivityLogService = adminActivityLogService ?? throw new ArgumentNullException(nameof(adminActivityLogService));
        }

        /// <summary>
        /// Xử lý thanh toán - tạo đơn hàng và ghi nhận giao dịch
        /// </summary>
        public async Task<PaymentResult> ProcessCheckoutAsync(int userId, int packageId, string paymentMethod, 
            string fullName, string email, string phone, string? company)
        {
            try
            {
                // Lấy thông tin gói dịch vụ
                var package = await _context.Packages
                    .Where(p => p.ID == packageId)
                    .FirstOrDefaultAsync();

                if (package == null)
                {
                    return new PaymentResult 
                    { 
                        Success = false, 
                        Message = "Gói dịch vụ không tồn tại" 
                    };
                }

                // Lấy thông tin user
                var user = await _context.UserIpsses
                    .Where(u => u.Id == userId)
                    .FirstOrDefaultAsync();

                if (user == null)
                {
                    return new PaymentResult 
                    { 
                        Success = false, 
                        Message = "Người dùng không tồn tại" 
                    };
                }

                // Tạo ghi nhận giao dịch
                var transaction = new UserTransaction
                {
                    UserId = userId,
                    TimeCreated = DateTime.UtcNow,
                    Amount = package.Price,
                    AmountBefore = user.Balance,
                    AmountAfter = user.Balance - package.Price,
                    Type = (byte)TransactionType.PackagePayment, // 1 = Thanh toán gói
                    RefId = packageId,
                    ExtraData = $"Method:{paymentMethod}|Name:{fullName}|Email:{email}|Phone:{phone}|Company:{company}"
                };

                _context.UserTransactions.Add(transaction);
                
                // Cập nhật số dư user
                user.Balance = transaction.AmountAfter;
                _context.UserIpsses.Update(user);

                await _context.SaveChangesAsync();

                // Log vào AdminActivityLog
                await _adminActivityLogService.LogAsync<UserTransaction>(
                    adminUserId: null,
                    action: "Create",
                    oldValue: null,
                    newValue: transaction,
                    description: $"Thanh toán gói {package.Name} bằng {paymentMethod}"
                );

                return new PaymentResult
                {
                    Success = true,
                    Message = "Thanh toán thành công",
                    TransactionId = transaction.Id,
                    Amount = transaction.Amount
                };
            }
            catch (Exception ex)
            {
                return new PaymentResult 
                { 
                    Success = false, 
                    Message = $"Lỗi xử lý thanh toán: {ex.Message}" 
                };
            }
        }

        /// <summary>
        /// Lấy lịch sử thanh toán của user
        /// </summary>
        public async Task<List<UserTransaction>> GetUserPaymentHistoryAsync(int userId)
        {
            return await _context.UserTransactions
                .Where(t => t.UserId == userId && t.Type == (byte)TransactionType.PackagePayment)
                .OrderByDescending(t => t.TimeCreated)
                .ToListAsync();
        }

        /// <summary>
        /// Enum loại giao dịch
        /// </summary>
        public enum TransactionType
        {
            PackagePayment = 1,      // Thanh toán gói
            Refund = 2,              // Hoàn tiền
            Transfer = 3,            // Chuyển tiền
            Manual = 4               // Điều chỉnh thủ công
        }
    }

    /// <summary>
    /// Model kết quả thanh toán
    /// </summary>
    public class PaymentResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public long TransactionId { get; set; }
        public decimal Amount { get; set; }
    }
}
