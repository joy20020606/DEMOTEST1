using AutoMapper;
using Microsoft.Extensions.Options;
using RTWatchM_API.Contracts;
using RTWatchM_API.Models;
using DB = RTWatchM_API.Models.DbRepository;

namespace RTWatchM_API.Services
{
    /// <summary>
    /// 資料倉儲的包裝類別
    ///
    /// <para>放置所有 EF 的倉儲資料</para>
    /// </summary>
    public partial class RepositoryWrapper : IRepositoryWrapper
    {
        private readonly IMapper _mapper;
        private DB.FemetContext _context;
        private DB.MemberContext _memberContext;

        /// <summary>
        /// 取得 EF 的 Context
        /// </summary>
        public DB.FemetContext DbContext => _context;

        /// <summary>
        /// 取得 EF 的 Member Context
        /// </summary>
        public DB.MemberContext MemberContext => _memberContext;

        /// <summary>
        /// 初始化 <see cref="RepositoryWrapper"/>
        /// </summary>
        /// <param name="context">EF Context</param>
        /// <param name="memberContext">會員相關 Context</param>
        /// <param name="mapper">AutoMapper</param>
        public RepositoryWrapper(DB.FemetContext context, DB.MemberContext memberContext, IMapper mapper)
        {
            _memberContext = memberContext;
            _context = context;
            _mapper = mapper;
        }


        /// <inheritdoc/>
        public IMapper Mapper => _mapper;

  }
}