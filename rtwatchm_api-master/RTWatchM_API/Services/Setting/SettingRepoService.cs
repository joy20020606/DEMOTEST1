using AutoMapper;
using RTWatchM_API.Contracts;
using RTWatchM_API.Models;
using System.Linq.Expressions;
using DB = RTWatchM_API.Models.DbRepository;

namespace RTWatchM_API.Services
{
    /// <summary>
    /// VitalSignRecord 的資料倉儲
    /// </summary>
    public class SettingRepoService : RepoBaseService<DB.Setting, Setting, string>
    {
        private DB.FemetContext _context;
        private readonly IMapper _mapper;

        /// <summary>
        /// 初始化 <see cref="VitalSignRecordRepositoryService"/>
        /// </summary>
        /// <param name="context"><see cref="DB.FemetContext"/></param>
        /// <param name="mapper">Auto mapper</param>
        public SettingRepoService(DB.FemetContext context, IMapper mapper) : base(context, mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        /// <inheritdoc/>
        public override void Create(Setting entity)
        {
            _context.Settings.Add(_mapper.Map<DB.Setting>(entity));
        }

        /// <inheritdoc/>
        public override void Update(Setting entity)
        {
            var data = _context.Settings.Single(x => x.GroupNo == entity.GroupNo);
            _context.Settings.Update(_mapper.Map(entity, data));
        }

        /// <inheritdoc/>
        public override void Delete(Setting entity)
        {
            _context.Settings.Remove(_context.Settings.Single(x => x.GroupNo == entity.GroupNo));
        }

        /// <inheritdoc/>
        public override Task<List<Setting>> GetAllAsync()
        {
            return Task.FromResult(_mapper.Map<List<Setting>>(
                _context.Settings
                .AsEnumerable()));
        }

        /// <inheritdoc/>
        public override Task<List<Setting>> GetByCondtionAsync(Expression<Func<DB.Setting, bool>> expression)
        {
            return Task.FromResult(_mapper.Map<List<Setting>>(
                _context.Settings
                .Where(expression)
                .AsEnumerable()));
        }

        /// <inheritdoc/>
        public override Task<Setting> GetByIdAsync(string id)
        {
            return Task.FromResult(_mapper.Map<Setting>(
                _context.Settings
                .FirstOrDefault(x => x.GroupNo == id)));
        }
    }
}