using AutoMapper;
using DB = RTWatchM_API.Models.DbRepository;
using RTWatchM_API.Models;


namespace RTWatchM_API.Services
{
    /// <summary>
    /// RefreshToken 的資料倉儲
    /// </summary>
    public class RefreshTokenViewRepoService : RepoReadOnlyBaseService<DB.RefreshTokensView, RefreshTokensView, uint>
    {
        private readonly DB.MemberContext _context;
        private readonly IMapper _mapper;

        /// <summary>
        /// 需要注入相依的服務
        ///  初始化 <see cref="RefreshTokenViewRepoService"/> 
        /// </summary>
        /// <param name="context"><see cref="DB.MemberContext"/></param>
        /// <param name="mapper">Auto mapper</param>
        public RefreshTokenViewRepoService(DB.MemberContext context, IMapper mapper) : base(context, mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public override Task<RefreshTokensView> GetByIdAsync(uint id)
        {
            return Task.FromResult(_mapper.Map<RefreshTokensView>(_context.RefreshTokens.Where(x => x.Id == id).FirstOrDefault()));
        }
    }
}
