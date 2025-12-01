using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using static Core.Common.Constain;

namespace Core.Models.PageQuery
{

    public class PaginationQuery
    {
        /// <summary>
        /// Tìm kiếm
        /// </summary>
        public string? SearchTerm { get; set; }
        /// <summary>
        /// Đếm số lượng
        /// </summary>
        public bool? CountData { get; set; } = CorePaging.COUNT_DATA;
        /// <summary>
        /// Tên sắp xếp
        /// </summary>
        public string? SortColumn { get; set; }
        /// <summary>
        /// Sắp xếp tăng dần
        /// </summary>
        public string? SortDirection { get; set; } = CorePaging.SORT_DIRECTION;
        /// <summary>
        /// Số trang
        /// </summary>
        public int PageIndex { get; set; } = CorePaging.PAGE_INDEX;
        /// <summary>
        /// Kích cỡ trang
        /// </summary>
        public int PageSize { get; set; } = CorePaging.PAGE_SIZE;
    }
    public class PagingSP
    {
        public PagingSP(int totalCount, int pageIndex, int pageSize, int totalPages)
        {
            TotalCount = totalCount;
            PageIndex = pageIndex;
            PageSize = pageSize;
            TotalPages = totalPages;
        }
        public int TotalCount { get; }
        public int PageIndex { get; }
        public int PageSize { get; }
        public int TotalPages { get; }
    }
    public class PaginationService<T> where T : class
    {
        public PagingSP Paging { get; set; }
        public IList<T> Data { get; set; }

        public PaginationService()
        {

        }
        public PaginationService(IList<T> Data, int totalCount, int pageIndex, int pageSize, int totalPages)
        {
            Paging = new PagingSP(totalCount, pageIndex, pageSize, totalPages);
            Data = Data;
        }

        /// <summary>
        ///  phân trang, sắp xếp,tổng số lượng
        /// </summary>
        /// <param name="query">lệnh truy vấn</param>
        /// <param name="pageIndex">số trang</param>
        /// <param name="pageSize">kích cỡ trang</param>
        /// <param name="countData">cho phép đếm số lượng</param>
        /// <param name="sortBy">cột sắp xếp</param>
        /// <param name="sortDirection">thứ tự tăng dần</param>
        /// <returns></returns>
        public async Task<PaginationService<T>> GetPagedAsync(
            IQueryable<T> query,
            bool? countData = CorePaging.COUNT_DATA,
            int pageIndex = CorePaging.PAGE_INDEX,
            int pageSize = CorePaging.PAGE_INDEX,
            string? sortBy = null,
            string sortDirection = CorePaging.SORT_DIRECTION,
            CancellationToken cancellationToken = default)
        {
            var result = new PaginationService<T>();
            var totalData = 0;
            if (countData != null && countData == true)
            {
                totalData = await query.CountAsync(cancellationToken);
            }
            if (!string.IsNullOrEmpty(sortBy))
            {
                query = query.OrderByAsync(sortBy, sortDirection);
            }
            result.Data = await query.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
            result.Paging = new PagingSP(totalData, pageIndex, pageSize, (int)Math.Ceiling((double)totalData / pageSize));
            return result;
        }

        /// <summary>
        ///  phân trang, sắp xếp,tổng số lượng
        /// </summary>
        /// <param name="list">danh sách</param>
        /// <param name="pageIndex">số trang</param>
        /// <param name="pageSize">kích cỡ trang</param>
        /// <param name="countData">cho phép đếm số lượng</param>
        /// <param name="sortBy">cột sắp xếp</param>
        /// <param name="sortDirection">thứ tự tăng dần</param>
        /// <returns></returns>
        public PaginationService<T> GetListPaged(
            List<T> list,
            bool countData = CorePaging.COUNT_DATA,
            int pageIndex = CorePaging.PAGE_INDEX,
            int pageSize = CorePaging.PAGE_INDEX,
            string? sortBy = null,
            string sortDirection = CorePaging.SORT_DIRECTION)
        {
            var result = new PaginationService<T>();
            var totalData = 0;
            if (countData)
            {
                totalData = list.Count;
            }
            if (!string.IsNullOrEmpty(sortBy))
            {
                list = list.AsQueryable().OrderByAsync(sortBy, sortDirection).ToList();
            }
            result.Data = list.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
            result.Paging = new PagingSP(totalData, pageIndex, pageSize, (int)Math.Ceiling((double)totalData / pageSize));
            return result;
        }
    }
    public static class IQueryableExtensions
    {
        public static IQueryable<T> OrderByAsync<T>(this IQueryable<T> source, string propertyName, string sortDirection)
        {
            var parameter = Expression.Parameter(typeof(T), "p");
            var property = Expression.Property(parameter, propertyName);
            var lambda = Expression.Lambda(property, parameter);
            var methodName = sortDirection == CorePaging.SORT_DIRECTION ? "OrderBy" : "OrderByDescending";
            var resultExpression = Expression.Call(typeof(Queryable), methodName, new Type[] { typeof(T), property.Type }, source.Expression, lambda);

            return source.Provider.CreateQuery<T>(resultExpression);
        }
    }
}