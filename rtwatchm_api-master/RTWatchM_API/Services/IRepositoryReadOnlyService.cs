using RTWatchM_API.Models;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace RTWatchM_API.Services
{
    /// <summary>
    /// 資料倉儲唯讀介面
    /// </summary>
    /// <typeparam name="TDestination">回傳類別</typeparam>
    /// <typeparam name="TSource">比較條件類別</typeparam>
    /// <typeparam name="TId">泛型類別</typeparam>
    public interface IRepositoryReadOnlyService<TSource, TDestination, TId> where TDestination : class, new()
    {
        /// <summary>
        /// 取得所有資料
        /// </summary>
        /// <returns>傳回 <see cref="IEnumerable{T}"/> 的陣列 </returns>
        Task<List<TDestination>> GetAllAsync();

        /// <summary>
        /// 取得指定排序的所有資料
        /// </summary>
        /// <param name="columnName">指定欄位</param>
        /// <param name="isAsc">排序方式</param>
        /// <returns>傳回 <see cref="List{T}"/></returns>
        Task<List<TDestination>> GetAllBySortAsync(string columnName,bool isAsc=true);

        /// <summary>
        /// 取得指定條件的資料
        /// </summary>
        /// <param name="expression">指定條件</param>
        /// <returns>傳回 <see cref="IEnumerable{T}"/> 的陣列</returns>
        Task<List<TDestination>> GetByCondtionAsync(Expression<Func<TSource, bool>> expression);

        /// <summary>
        /// 取得指定 Id 的內容
        /// </summary>
        /// <param name="id">DB的Id內容</param>
        /// <returns>回傳指定 <paramref name="id"/> 的資料</returns>
        Task<TDestination> GetByIdAsync(TId id);

        /// <summary>
        /// 判斷 Id 內容是否存在
        /// </summary>
        /// <param name="id">DB的Id內容</param>
        /// <returns>回傳<paramref name="id"/>判斷結果</returns>
        Task<bool> IsExistAsync(TId id);
    }
}