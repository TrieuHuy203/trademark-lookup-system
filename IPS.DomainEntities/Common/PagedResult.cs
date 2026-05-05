using System;
using System.Collections.Generic;

namespace IPS.DomainEntities.Common
{

    public class PagedResult
    {
        public PagedResult(int pageSize, int pageIndex, int totalItems)
        {
            PageIndex = pageIndex;
            PageSize = pageSize;
            TotalItems = totalItems;
        }

        /// <summary>
        /// Tổng số bản ghi
        /// </summary>
        public int TotalItems { get; private set; }

        /// <summary>
        /// Tổng số trang
        /// </summary>
        public int TotalPages => (int)Math.Ceiling((double)TotalItems / PageSize);

        public int PageSize { get; set; }

        /// <summary>
        /// Có trang trước hay không
        /// </summary>
        public bool HasPreviousPage => PageIndex > 1;

        public int PageIndex { get; set; }

        /// <summary>
        /// Có trang sau hay không
        /// </summary>
        public bool HasNextPage => PageIndex < TotalPages;

    }

    /// <summary>
    /// Lớp kết quả phân trang
    /// </summary>
    /// <typeparam name="T">Kiểu dữ liệu của danh sách</typeparam>
    public class PagedResult<T> : PagedResult where T : class
    {
        /// <summary>
        /// Danh sách dữ liệu
        /// </summary>
        public IEnumerable<T> Data { get; set; }

        public PagedResult(int pageSize, int pageIndex, IEnumerable<T> data, int totalItems) : base(pageSize, pageIndex, totalItems)
        {
            Data = data;
        }
    }
}