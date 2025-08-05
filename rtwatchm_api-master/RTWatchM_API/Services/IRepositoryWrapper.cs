using AutoMapper;
using RTWatchM_API.Contracts;
using DB = RTWatchM_API.Models.DbRepository;
using RTWatchM_API;
using RTWatchM_API.Models;

namespace RTWatchM_API.Services
{
    /// <summary>
    /// 資料倉儲的包裝類別
    /// <para>放置所有 EF 的倉儲介面</para>
    /// </summary>
    public partial interface IRepositoryWrapper
    {
        /// <summary>
        ///  Auto Mapper
        /// </summary>
        public IMapper Mapper { get; }

       

      

        
    }
}