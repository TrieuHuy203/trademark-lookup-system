using IPS.DomainEntities;
using IPS.DomainEntities.SHTT;
using IPS.DomainEntities.Common;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IPS.DAL.Repositories
{
    public class UserRepository
    {
        private readonly ShttContext _context;

        /// <summary>
        /// Khởi tạo repository với context
        /// </summary>
        /// <param name="context">Database context</param>
        public UserRepository(ShttContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Lấy tất cả người dùng
        /// </summary>
        /// <returns>Danh sách người dùng</returns>
        public async Task<IEnumerable<UserIpss>> GetAllUsersAsync()
        {
            return await _context.UserIpsses.ToListAsync();
        }

        /// <summary>
        /// Lấy danh sách người dùng có phân trang và tìm kiếm
        /// </summary>
        /// <param name="pageIndex">Số trang</param>
        /// <param name="pageSize">Số bản ghi trên mỗi trang</param>
        /// <param name="userId">ID người dùng để tìm kiếm (tùy chọn)</param>
        /// <param name="email">Email để tìm kiếm (tùy chọn)</param>
        /// <param name="fromDate">Ngày tạo từ (tùy chọn)</param>
        /// <param name="toDate">Ngày tạo đến (tùy chọn)</param>
        /// <returns>Danh sách người dùng có phân trang và lọc theo các tiêu chí</returns>
        public async Task<PagedResult<UserIpss>> GetPagedUsersAsync(int pageIndex, int pageSize, int? userId, string email, string lastName, string firstName, bool? isVerifiedEmail, DateTime? fromDate, DateTime? toDate, int? roleId = null, DateTime? lastLoginFrom = null, DateTime? lastLoginTo = null, decimal? balanceMin = null, decimal? balanceMax = null, string? q = null)
        {
            // Đảm bảo pageNumber bắt đầu từ 1
            pageIndex = pageIndex < 1 ? 1 : pageIndex;
            
            // Tạo truy vấn cơ bản
            var query = _context.UserIpsses.AsQueryable();
            
            // Áp dụng các điều kiện tìm kiếm
            if (userId.HasValue)
            {
                query = query.Where(u => u.Id == userId.Value);
            }
            
            if (!string.IsNullOrWhiteSpace(email))
            {
                query = query.Where(u => u.Email.Contains(email));
            }

            if (!string.IsNullOrWhiteSpace(lastName))
            {
                query = query.Where(u => u.LastName.Contains(lastName));
            }

            if (!string.IsNullOrWhiteSpace(firstName))
            {
                query = query.Where(u => u.FirstName.Contains(firstName));
            }

            // General keyword search across multiple fields (q)
            if (!string.IsNullOrWhiteSpace(q))
            {
                var qt = q.Trim();
                if (int.TryParse(qt, out var qid))
                {
                    query = query.Where(u => u.Id == qid || u.Email.Contains(qt) || u.FirstName.Contains(qt) || u.LastName.Contains(qt));
                }
                else
                {
                    query = query.Where(u => u.Email.Contains(qt) || u.FirstName.Contains(qt) || u.LastName.Contains(qt));
                }
            }

            if (isVerifiedEmail.HasValue)
            {
                query = query.Where(u => u.IsVerifiedEmail == isVerifiedEmail.Value);
            }
            
            if (fromDate.HasValue)
            {
                query = query.Where(u => u.TimeCreated >= fromDate.Value);
            }
            
            if (toDate.HasValue)
            {
                // Thêm 1 ngày vào toDate để bao gồm cả ngày kết thúc
                var nextDay = toDate.Value.AddDays(1);
                query = query.Where(u => u.TimeCreated < nextDay);
            }

            // Lọc theo vai trò nếu có
            if (roleId.HasValue)
            {
                int rid = roleId.Value;
                query = query.Where(u => _context.UserRoles.Any(ur => ur.UserId == u.Id && ur.RoleId == rid));
            }

            // Lọc theo thời gian đăng nhập cuối
            if (lastLoginFrom.HasValue)
            {
                query = query.Where(u => u.TimeLastLogin.HasValue && u.TimeLastLogin >= lastLoginFrom.Value);
            }
            if (lastLoginTo.HasValue)
            {
                var next = lastLoginTo.Value.AddDays(1);
                query = query.Where(u => u.TimeLastLogin.HasValue && u.TimeLastLogin < next);
            }

            // Lọc theo số dư
            if (balanceMin.HasValue)
            {
                query = query.Where(u => u.Balance >= balanceMin.Value);
            }
            if (balanceMax.HasValue)
            {
                query = query.Where(u => u.Balance <= balanceMax.Value);
            }
            
            // Đếm tổng số bản ghi sau khi lọc
            var totalItems = await query.CountAsync();
            
            // Lấy dữ liệu theo trang sau khi lọc
            var data = await query
                .OrderByDescending(u => u.TimeCreated)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();


            return new PagedResult<UserIpss>(pageSize, pageIndex, data, totalItems);
            
        }

        /// <summary>
        /// Lấy tất cả roles (dùng để tạo select filter)
        /// </summary>
        public async Task<List<Role>> GetAllRolesAsync()
        {
            return await _context.Roles.OrderBy(r => r.Name).ToListAsync();
        }

        /// <summary>
        /// Lấy thông tin người dùng theo ID
        /// </summary>
        /// <param name="id">ID của người dùng</param>
        /// <returns>Thông tin người dùng</returns>
        public async Task<UserIpss?> GetUserByIdAsync(int id)
        {
            return await _context.UserIpsses.FindAsync(id);
        }

        /// <summary>
        /// Lấy danh sách Role (entity Role) được gán cho user
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<List<Role>> GetRolesForUserAsync(int userId)
        {
            return await _context.UserRoles
                .Where(ur => ur.UserId == userId)
                .Include(ur => ur.Role)
                .Select(ur => ur.Role)
                .ToListAsync();
        }

        /// <summary>
        /// Lấy thông tin người dùng theo email
        /// </summary>
        /// <param name="email">Email của người dùng</param>
        /// <returns>Thông tin người dùng</returns>
        public async Task<UserIpss?> GetUserByEmailAsync(string email)
        {
            return await _context.UserIpsses
                .FirstOrDefaultAsync(u => u.Email == email);
        }


 // [T.T] // thêm người dùng mới 
        /// <summary>
        /// Thêm người dùng mới vào database
        /// </summary>
      
        public async Task AddUserAsync(UserIpss user) 
        {
            _context.UserIpsses.Add(user); // Thêm người dùng vào DbSet
            await _context.SaveChangesAsync(); // Lưu thay đổi vào database
        }

// [T.T] // sửa thông tin người dùng
        /// <summary>
        /// Cập nhật thông tin người dùng
        /// </summary>
        /// <param name="user">Entity user đã được cập nhật</param>
        public async Task UpdateUserAsync(UserIpss user)
        {
            // Gắn trạng thái Modified và lưu
            _context.UserIpsses.Update(user); // 
            await _context.SaveChangesAsync();
        }

// [T.T] // xóa người dùng
        /// <summary>
        /// Xóa người dùng theo entity
        /// </summary>
        /// <param name="user">Entity user cần xóa</param>
        public async Task DeleteUserAsync(UserIpss user)
        {
            // Soft-delete: mark user as deleted and set timestamp. Keep related data.
            user.IsDeleted = true;
            user.TimeDeleted = DateTime.UtcNow;
            _context.UserIpsses.Update(user);
            await _context.SaveChangesAsync();
        }
// [T.T] // xóa người dùng
        /// <summary>
        /// Xóa người dùng theo Id
        /// </summary>
        /// <param name="id">Id của người dùng</param>
        public async Task<bool> DeleteUserAsync(int id)
        {
            var user = await GetUserByIdAsync(id);
            if (user == null) return false;
            // Soft-delete: mark user as deleted, set timestamp, and save
            user.IsDeleted = true;
            user.TimeDeleted = DateTime.UtcNow;
            _context.UserIpsses.Update(user);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}