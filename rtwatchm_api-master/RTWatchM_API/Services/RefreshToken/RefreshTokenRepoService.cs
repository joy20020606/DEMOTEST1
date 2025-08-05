using AutoMapper;
using DB = RTWatchM_API.Models.DbRepository;
using RTWatchM_API.Models;
using System.Linq.Expressions;


namespace RTWatchM_API.Services
{
    /// <summary>
    /// RefreshToken 的資料倉儲
    /// </summary>
    public class RefreshTokenRepoService : RepoBaseService<DB.RefreshToken, RefreshToken, uint>
    {
        private readonly NLog.Logger _logger = NLog.LogManager.GetCurrentClassLogger();
        private readonly DB.MemberContext _context;
        private readonly IMapper _mapper;

        /// <summary>
        /// 需要注入相依的服務
        ///  初始化 <see cref="RefreshTokenRepoService"/> 
        /// </summary>
        /// <param name="context"><see cref="DB.MemberContext"/></param>
        /// <param name="mapper">Auto mapper</param>
        public RefreshTokenRepoService(DB.MemberContext context, IMapper mapper) : base(context, mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public override void Update(RefreshToken entity)
        {
            var data = _context.RefreshTokens.Single(x => x.Id == entity.Id);
            _context.RefreshTokens.Update(_mapper.Map(entity, data));
        }

        public override void Delete(RefreshToken entity)
        {
            _context.RefreshTokens.Remove(_context.RefreshTokens.Single(x => x.Id == entity.Id));
        }


        public override Task<RefreshToken> GetByIdAsync(uint id)
        {
            throw new NotImplementedException();
        }
    }
}
