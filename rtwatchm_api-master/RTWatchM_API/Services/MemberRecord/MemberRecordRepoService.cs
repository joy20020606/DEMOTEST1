using AutoMapper;
using Microsoft.EntityFrameworkCore;
using RTWatchM_API.Contracts;
using RTWatchM_API.Models;
using System.Linq.Expressions;
using DB = RTWatchM_API.Models.DbRepository;

namespace RTWatchM_API.Services
{
    /// <summary>
    /// MemberRecord 的資料倉儲
    /// </summary>
    public class MemberRecordRepoService : RepoBaseService<DB.MemberRecord, MemberRecord, string>
    {
        private DB.FemetContext _context;
        private readonly IMapper _mapper;

        /// <summary>
        /// 初始化 <see cref="MemberRecordRepoService"/>
        /// </summary>
        /// <param name="context"><see cref="DB.FemetContext"/></param>
        /// <param name="mapper">Auto mapper</param>
        public MemberRecordRepoService(DB.FemetContext context, IMapper mapper) : base(context, mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        /// <inheritdoc/>
        public override void Update(MemberRecord entity)
        {
            var data = _context.MemberRecords.Single(x => x.Id == entity.Id);
            _context.MemberRecords.Update(_mapper.Map(entity, data));
        }

        /// <inheritdoc/>
        public override void Delete(MemberRecord entity)
        {
            _context.MemberRecords.Remove(_context.MemberRecords.Single(x => x.Id == entity.Id));
        }

        /// <inheritdoc/>
        public override Task<MemberRecord> GetByIdAsync(string id)
        {
            return Task.FromResult(_mapper.Map<MemberRecord>(_context.MemberRecords.Where(x => x.Id == id).FirstOrDefault()));
        }

        /// <inheritdoc/>
        public override Task<List<MemberRecord>> GetAllAsync()
        {
            return Task.FromResult(_mapper.Map<List<MemberRecord>>(
                _context.MemberRecords
                .Include(x => x.PatientCaseRecord)
                .AsEnumerable()));
        }

        public override Task<List<MemberRecord>> GetByCondtionAsync(Expression<Func<DB.MemberRecord, bool>> expression)
        {
            return Task.FromResult(_mapper.Map<List<MemberRecord>>(
                _context.MemberRecords
                .Where(expression)
                .AsEnumerable()));
        }

    }
}