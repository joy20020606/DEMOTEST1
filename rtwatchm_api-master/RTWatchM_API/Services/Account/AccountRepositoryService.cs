using AutoMapper;
using DB = RTWatchM_API.Models.DbRepository;
using RTWatchM_API.Models;
using System.Linq.Expressions;


namespace RTWatchM_API.Services
{
    /// <summary>
    /// Account 的資料倉儲
    /// </summary>
    public class AccountRepositoryService : RepoBaseService<DB.Account, Account, string>
    {
        private readonly NLog.Logger _logger = NLog.LogManager.GetCurrentClassLogger();
        private readonly DB.MemberContext _context;
        private readonly IMapper _mapper;

        /// <summary>
        /// 需要注入相依的服務
        ///  初始化 <see cref="AccountRepositoryService"/> 
        /// </summary>
        /// <param name="context"><see cref="DB.MemberContext"/></param>
        /// <param name="mapper">Auto mapper</param>
        public AccountRepositoryService(DB.MemberContext context, IMapper mapper) : base(context, mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public override void Update(Account entity)
        {
            var data = _context.Accounts.Single(x => x.Id == entity.Id);
            _context.Accounts.Update(_mapper.Map(entity, data));
        }

        public override void Delete(Account entity)
        {
            _context.Accounts.Remove(_context.Accounts.Single(x => x.Id == entity.Id));
        }

        public override Task<Account> GetByIdAsync(string id)
        {
            return Task.FromResult(_mapper.Map<Account>(_context.Accounts.Where(x => x.Id == id).FirstOrDefault()));
        }


        public override Task<List<Account>> GetAllAsync()
        {
            return Task.FromResult(_mapper.Map<List<Account>>(
                _context.Accounts
                .AsEnumerable()));
        }

        public override Task<List<Account>> GetByCondtionAsync(Expression<Func<DB.Account, bool>> expression)
        {
            return Task.FromResult(_mapper.Map<List<Account>>(
                _context.Accounts
                .Where(expression)));
        }

    }
}
