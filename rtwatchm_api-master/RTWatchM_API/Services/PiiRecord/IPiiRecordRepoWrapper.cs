using AutoMapper;
using RTWatchM_API.Models;
using RTWatchM_API.Contracts;
using DB = RTWatchM_API.Models.DbRepository;

namespace RTWatchM_API.Services
{
    /// <summary>
    /// 資料倉儲的包裝類別
    /// <para>放置所有 EF 的倉儲介面</para>
    /// </summary>
    public partial interface IRepositoryWrapper
    {

        /// <summary>
        /// <see cref="PiiRecord"/> 個資內容介面
        /// </summary>
        IRepoBaseService<DB.PiiRecord, PiiRecord, int> PiiRecordRepoService { get; }
    }
}