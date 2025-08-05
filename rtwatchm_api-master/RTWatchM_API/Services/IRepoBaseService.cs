namespace RTWatchM_API.Services
{
    /// <summary>
    /// 所有 CRUD 的資料服務
    /// </summary>
    public interface IRepoBaseService<TSource, TDestination, TId> : IRepositoryService<TDestination>, IRepositoryReadOnlyService<TSource, TDestination, TId> where TDestination : class, new()
    {
    }
}