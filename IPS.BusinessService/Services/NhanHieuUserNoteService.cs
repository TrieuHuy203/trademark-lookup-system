using IPS.DAL.Repositories;
using IPS.DomainEntities.SHTT;
using IPS.DomainEntities.Common;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace IPS.BusinessService.Services
{
    public class NhanHieuUserNoteService
    {
        private readonly NhanHieuUserNoteRepository _nhanHieuUserNoteRepository;

        /// <summary>
        /// Khởi tạo service với repository
        /// </summary>
        /// <param name="nhanHieuUserNoteRepository">Repository xử lý dữ liệu ghi chú người dùng về nhãn hiệu</param>
        public NhanHieuUserNoteService(NhanHieuUserNoteRepository nhanHieuUserNoteRepository)
        {
            _nhanHieuUserNoteRepository = nhanHieuUserNoteRepository;
        }

        /// <summary>
        /// Lấy danh sách ghi chú của người dùng về nhãn hiệu có phân trang và tìm kiếm
        /// </summary>
        /// <param name="pageNumber">Số trang</param>
        /// <param name="pageSize">Số bản ghi trên mỗi trang</param>
        /// <param name="userId">ID người dùng (tùy chọn)</param>
        /// <param name="nhanHieuSoDon">Số đơn nhãn hiệu (tùy chọn)</param>
        /// <param name="autoNumber">Số tự tăng (tùy chọn)</param>
        /// <param name="fromDate">Thời gian tạo từ (tùy chọn)</param>
        /// <param name="toDate">Thời gian tạo đến (tùy chọn)</param>
        /// <returns>Danh sách ghi chú của người dùng về nhãn hiệu có phân trang và lọc theo các tiêu chí</returns>
        public async Task<PagedResult<NhanHieuUserNote>> GetPagedNhanHieuUserNotesAsync(int pageNumber, int pageSize, int? userId, string nhanHieuSoDon, long? autoNumber, DateTime? fromDate, DateTime? toDate)
        {
            return await _nhanHieuUserNoteRepository.GetPagedNhanHieuUserNotesAsync(pageNumber, pageSize, userId, nhanHieuSoDon, autoNumber, fromDate, toDate);
        }

        /// <summary>
        /// Lấy thông tin ghi chú của người dùng về nhãn hiệu theo ID
        /// </summary>
        /// <param name="userId">ID của người dùng</param>
        /// <param name="nhanHieuSoDon">Số đơn nhãn hiệu</param>
        /// <param name="autoNumber">Số tự tăng</param>
        /// <returns>Thông tin ghi chú của người dùng về nhãn hiệu</returns>
        public async Task<NhanHieuUserNote?> GetNhanHieuUserNoteByKeysAsync(int userId, string nhanHieuSoDon, long autoNumber)
        {
            return await _nhanHieuUserNoteRepository.GetNhanHieuUserNoteByKeysAsync(userId, nhanHieuSoDon, autoNumber);
        }
    }
} 