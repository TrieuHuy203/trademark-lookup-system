using IPS.DAL.Repositories;
using IPS.DomainEntities.SHTT;
using IPS.DomainEntities.Common;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace IPS.BusinessService.Services
{
    // // [windsurf]: Service xử lý nghiệp vụ liên quan đến NhanhieuBookmark
    public class NhanhieuBookmarkService 
    {
        private readonly NhanhieuBookmarkRepository _nhanhieuBookmarkRepository;

        // // [windsurf]: Khởi tạo service với repository
        // // [windsurf]: @param nhanhieuBookmarkRepository: Repository xử lý dữ liệu bookmark nhãn hiệu
        public NhanhieuBookmarkService(NhanhieuBookmarkRepository nhanhieuBookmarkRepository)
        {
            _nhanhieuBookmarkRepository = nhanhieuBookmarkRepository;
        }

        // // [windsurf]: Lấy danh sách bookmark nhãn hiệu có phân trang và tìm kiếm
        // // [windsurf]: @param pageNumber: Số trang
        // // [windsurf]: @param pageSize: Số bản ghi trên mỗi trang
        // // [windsurf]: @param listId: ID của bookmark list để tìm kiếm (tùy chọn)
        // // [windsurf]: @param soDon: Số đơn nhãn hiệu để tìm kiếm (tùy chọn)
        // // [windsurf]: @param fromDate: Ngày tạo từ (tùy chọn)
        // // [windsurf]: @param toDate: Ngày tạo đến (tùy chọn)
        // // [windsurf]: @returns: Danh sách bookmark nhãn hiệu có phân trang và lọc theo các tiêu chí
        public async Task<PagedResult<NhanhieuBookmark>> GetPagedNhanhieuBookmarksAsync(int pageNumber, int pageSize, int? listId, string soDon, DateTime? fromDate, DateTime? toDate)
        {
            return await _nhanhieuBookmarkRepository.GetPagedNhanhieuBookmarksAsync(pageNumber, pageSize, listId, soDon, fromDate, toDate);
        }

        // // [windsurf]: Lấy thông tin bookmark nhãn hiệu theo ListId và SoDon
        // // [windsurf]: @param listId: ID của bookmark list
        // // [windsurf]: @param soDon: Số đơn nhãn hiệu
        // // [windsurf]: @returns: Thông tin bookmark nhãn hiệu
        public async Task<NhanhieuBookmark> GetNhanhieuBookmarkAsync(int listId, string soDon)
        {
            return await _nhanhieuBookmarkRepository.GetNhanhieuBookmarkAsync(listId, soDon);
        }
    }
}
