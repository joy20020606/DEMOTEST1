namespace RTWatchM_API.Services
{
    /// <summary>
    /// 資料倉儲介面
    /// </summary>
    /// <typeparam name="T">泛型類別</typeparam>
    public interface IRepositoryService<T> where T : class, new()
    {
        /// <summary>
        /// 建立資料
        /// </summary>
        /// <param name="entity">資料內容</param>
        void Create(T entity);

        /// <summary>
        /// 更新資料
        /// </summary>
        /// <param name="entity">資料內容</param>
        void Update(T entity);

        /// <summary>
        /// 刪除資料
        /// </summary>
        /// <param name="entity">資料內容</param>
        void Delete(T entity);

        /// <summary>
        /// 儲存所有變更內容
        /// </summary>
        /// <returns>回傳執行結果</returns>
        Task<bool> SaveAsync();
    }
}