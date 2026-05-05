using IPS.BusinessService.Interfaces;
using IPS.DAL.Repositories;
using IPS.DomainEntities.SHTT;
using IPS.DomainEntities.Common;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace IPS.BusinessService.Services
{
    public class UserService : IUserService
    {
        private readonly UserRepository _userRepository;
        private readonly IAdminActivityLogService? _activityLogService;

        /// <summary>
        /// Khởi tạo service với repository
        /// </summary>
        /// <param name="userRepository">Repository xử lý dữ liệu người dùng</param>
        /// <param name="activityLogService">Service ghi log (optional)</param>
        public UserService(UserRepository userRepository, IAdminActivityLogService? activityLogService = null)
        {
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
            _activityLogService = activityLogService; // Optional - không throw nếu null
        }

        /// <summary>
        /// Lấy danh sách người dùng có phân trang và tìm kiếm
        /// </summary>
        /// <param name="pageNumber">Số trang</param>
        /// <param name="pageSize">Số bản ghi trên mỗi trang</param>
        /// <param name="userId">ID người dùng để tìm kiếm (tùy chọn)</param>
        /// <param name="email">Email để tìm kiếm (tùy chọn)</param>
        /// <param name="fromDate">Ngày tạo từ (tùy chọn)</param>
        /// <param name="toDate">Ngày tạo đến (tùy chọn)</param>
        /// <returns>Danh sách người dùng có phân trang và lọc theo các tiêu chí</returns>
        public async Task<PagedResult<UserIpss>> GetPagedUsersAsync(int pageNumber, int pageSize, int? userId, string? email, string? lastName, string? firstName, bool? isVerifiedEmail, DateTime? fromDate, DateTime? toDate, int? roleId = null, DateTime? lastLoginFrom = null, DateTime? lastLoginTo = null, decimal? balanceMin = null, decimal? balanceMax = null, string? q = null, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            // repository expects non-null email string; pass empty when null
            return await _userRepository.GetPagedUsersAsync(pageNumber, pageSize, userId, email ?? string.Empty, lastName ?? string.Empty, firstName ?? string.Empty, isVerifiedEmail, fromDate, toDate, roleId, lastLoginFrom, lastLoginTo, balanceMin, balanceMax, q);
        }

        /// <summary>
        /// Lấy tất cả roles để hiển thị trong search filter
        /// </summary>
        public async Task<List<IPS.DomainEntities.SHTT.Role>> GetAllRolesAsync()
        {
            return await _userRepository.GetAllRolesAsync();
        }

        /// <summary>
        /// Lấy thông tin người dùng theo ID
        /// </summary>
        /// <param name="id">ID của người dùng</param>
        /// <returns>Thông tin người dùng</returns>
        public async Task<UserIpss?> GetUserByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return await _userRepository.GetUserByIdAsync(id);
        }

        /// <summary>
        /// Lấy danh sách role của user
        /// </summary>
        public async Task<List<IPS.DomainEntities.SHTT.Role>> GetRolesForUserAsync(int userId, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return await _userRepository.GetRolesForUserAsync(userId);
        }

        /// <summary>
        /// Lấy thông tin người dùng theo email
        /// </summary>
        /// <param name="email">Email của người dùng</param>
        /// <returns>Thông tin người dùng</returns>
        public async Task<UserIpss?> GetUserByEmailAsync(string email, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(email)) throw new ArgumentException("email is required", nameof(email));
            cancellationToken.ThrowIfCancellationRequested();
            return await _userRepository.GetUserByEmailAsync(email);
        }


/// [T.T] thêm người dùng mới
/// <summary>
/// Thêm người dùng mới
/// </summary>
/// <param name="email">Email người dùng</param>
/// <param name="hashedPassword"> pass cho tk mới</param>
/// <param name="firstName"> Tên người dùng</param>
/// <param name="lastName"> Họ người dùng</param>
/// <param name="deviceLimit"> Giới hạn thiết bị </param>
/// <param name="limitBookmarkList"> Giới hạn danh sách bookmark </param>
/// <param name="limitNhanHieusInBookmarkList"> Giới hạn nhãn hiệu trong danh sách bookmark </param>
/// <param name="limitNhanHieuTienTrinhNotification"> Giới hạn nhãn hiệu tiến trình thông báo </param>
/// <param name="balance"> Số dư tài khoản </param>
/// <param name="isVerifiedEmail"> Email đã được xác thực </param>
/// <param name="logoCompanyPhoto"> Logo công ty </param>
        public async Task<(bool Success, string? ErrorMessage)> CreateUserAsync(
            string email,
            string hashedPassword,
            string firstName,
            string lastName,
            short? deviceLimit,
            int? limitBookmarkList = null,
            int? limitNhanHieusInBookmarkList = null,
            int? limitNhanHieuTienTrinhNotification = null,
            decimal? balance = null,
            bool isVerifiedEmail = false,
            string? logoCompanyPhoto = null,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(email)) return (false, "Email là bắt buộc");
            if (string.IsNullOrWhiteSpace(hashedPassword)) return (false, "Password là bắt buộc");

            cancellationToken.ThrowIfCancellationRequested();

            var existing = await _userRepository.GetUserByEmailAsync(email);
            if (existing != null)
            {
                return (false, "Email đã tồn tại");
            }

            var user = new UserIpss
            {
                Email = email,
                FirstName = firstName,
                LastName = lastName,
                LimitBookmarkList = limitBookmarkList,
                LimitNhanHieusInBookmarkList = limitNhanHieusInBookmarkList,
                LimitNhanHieuTienTrinhNotification = limitNhanHieuTienTrinhNotification,
                DeviceLimit = deviceLimit,
                Balance = balance ?? 0m,
                IsVerifiedEmail = isVerifiedEmail,
                LogoCompanyPhoto = logoCompanyPhoto,
                Password = hashedPassword
            };

            await _userRepository.AddUserAsync(user);
            
            // Ghi log (không ảnh hưởng kết quả nếu fail)
            try
            {
                if (_activityLogService != null)
                {
                    await _activityLogService.LogAsync(
                        adminUserId: null, // Sẽ cập nhật sau khi có HttpContext
                        action: "Create",
                        oldValue: (UserIpss?)null,
                        newValue: user,
                        description: $"Tạo user mới: {user.Email}"
                    );
                }
            }
            catch
            {
                // Ignore logging errors
            }
            
            return (true, null);
        }
///[T.T] sửa thông tin người dùng
        /// <summary>
        /// Cập nhật thông tin người dùng
        /// </summary>
       /// <param name="email">Email người dùng</param>

/// <param name="firstName"> Tên người dùng</param>
/// <param name="lastName"> Họ người dùng</param>
/// <param name="deviceLimit"> Giới hạn thiết bị </param>
/// <param name="limitBookmarkList"> Giới hạn danh sách bookmark </param>
/// <param name="limitNhanHieusInBookmarkList"> Giới hạn nhãn hiệu trong danh sách bookmark </param>
/// <param name="limitNhanHieuTienTrinhNotification"> Giới hạn nhãn hiệu tiến trình thông báo </param>
/// <param name="balance"> Số dư tài khoản </param>
/// <param name="isVerifiedEmail"> Email đã được xác thực </param>
/// <param name="logoCompanyPhoto"> Logo công ty </param>
        public async Task<(bool Success, string? ErrorMessage)> UpdateUserAsync(UserIpss user, CancellationToken cancellationToken = default)
        {
            if (user == null) return (false, "Dữ liệu người dùng không hợp lệ");
            cancellationToken.ThrowIfCancellationRequested();

            var existingByEmail = await _userRepository.GetUserByEmailAsync(user.Email);
            if (existingByEmail != null && existingByEmail.Id != user.Id)
            {
                return (false, "Email đã tồn tại");
            }

            var existing = await _userRepository.GetUserByIdAsync(user.Id);
            if (existing == null)
            {
                return (false, "Người dùng không tồn tại");
            }

            // Lưu giá trị cũ để log
            var oldUser = new UserIpss
            {
                Id = existing.Id,
                Email = existing.Email,
                FirstName = existing.FirstName,
                LastName = existing.LastName,
                Balance = existing.Balance,
                IsVerifiedEmail = existing.IsVerifiedEmail,
                DeviceLimit = existing.DeviceLimit,
                LimitBookmarkList = existing.LimitBookmarkList
            };

            existing.FirstName = user.FirstName;
            existing.LastName = user.LastName;
            existing.Email = user.Email;
            existing.DeviceLimit = user.DeviceLimit;
            existing.LimitBookmarkList = user.LimitBookmarkList;
            existing.LimitNhanHieusInBookmarkList = user.LimitNhanHieusInBookmarkList;
            existing.LimitNhanHieuTienTrinhNotification = user.LimitNhanHieuTienTrinhNotification;
            existing.Balance = user.Balance;
            existing.IsVerifiedEmail = user.IsVerifiedEmail;
            existing.LogoCompanyPhoto = user.LogoCompanyPhoto;

            if (!string.IsNullOrEmpty(user.Password))
            {
                existing.Password = user.Password;
                existing.TimeLastChangePassword = DateTime.UtcNow;
            }

            await _userRepository.UpdateUserAsync(existing);
            
            // Ghi log (không ảnh hưởng kết quả nếu fail)
            try
            {
                if (_activityLogService != null)
                {
                    await _activityLogService.LogAsync(
                        adminUserId: null, // Sẽ cập nhật sau khi có HttpContext
                        action: "Update",
                        oldValue: oldUser,
                        newValue: existing,
                        description: $"Cập nhật user: {existing.Email}"
                    );
                }
            }
            catch
            {
                // Ignore logging errors
            }
            
            return (true, null);
        }
 ///[T.T] xóa người dùng
        /// <summary>
        /// Xóa người dùng theo Id
        /// </summary>
        /// <param name="id">Id người dùng</param>
        public async Task<(bool Success, string? ErrorMessage)> DeleteUserAsync(int id, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var existing = await _userRepository.GetUserByIdAsync(id);
            if (existing == null)
            {
                return (false, "Người dùng không tồn tại");
            }

            // Lưu giá trị để log
            var deletedUser = new UserIpss
            {
                Id = existing.Id,
                Email = existing.Email,
                FirstName = existing.FirstName,
                LastName = existing.LastName
            };

            await _userRepository.DeleteUserAsync(existing);
            
            // Ghi log (không ảnh hưởng kết quả nếu fail)
            try
            {
                if (_activityLogService != null)
                {
                    await _activityLogService.LogAsync(
                        adminUserId: null,
                        action: "Delete",
                        oldValue: deletedUser,
                        newValue: (UserIpss?)null,
                        description: $"Xóa user: {deletedUser.Email}"
                    );
                }
            }
            catch
            {
                // Ignore logging errors
            }
            
            return (true, null);
        }

        /// <summary>
        /// Toggle soft-deleted state for a user: if deleted -> restore, else -> soft-delete
        /// </summary>
        public async Task<(bool Success, string? ErrorMessage)> ToggleDeletedAsync(int id, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var existing = await _userRepository.GetUserByIdAsync(id);
            if (existing == null)
            {
                return (false, "Người dùng không tồn tại");
            }

            // flip deleted flag
            existing.IsDeleted = !existing.IsDeleted;
            existing.TimeDeleted = existing.IsDeleted ? DateTime.UtcNow : (DateTime?)null;

            await _userRepository.UpdateUserAsync(existing);
            return (true, null);
        }
        
    }
} 