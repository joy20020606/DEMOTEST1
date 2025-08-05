using AutoMapper;
using RTWatchM_API.Contracts;
using RTWatchM_API.Models;
using System.Linq.Expressions;
using DB = RTWatchM_API.Models.DbRepository;

namespace RTWatchM_API.Services
{
    /// <summary>
    /// PatientCaseRecord 的資料倉儲
    /// </summary>
    public class PatientCaseRecordRepoService : RepoBaseService<DB.PatientCaseRecord, PatientCaseRecord, string>
    {
        private DB.FemetContext _context;
        private readonly IMapper _mapper;

        /// <summary>
        /// 初始化 <see cref="PatientCaseRecordRepoService"/>
        /// </summary>
        /// <param name="context"><see cref="DB.FemetContext"/></param>
        /// <param name="mapper">Auto mapper</param>
        public PatientCaseRecordRepoService(DB.FemetContext context, IMapper mapper) : base(context, mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        /// <inheritdoc/>
        public override void Update(PatientCaseRecord entity)
        {
            var data = _context.PatientCaseRecords.Single(x => x.Id == entity.Id);
            _context.PatientCaseRecords.Update(_mapper.Map(entity, data));
        }

        public override void Delete(PatientCaseRecord entity)
        {
            _context.PatientCaseRecords.Remove(_context.PatientCaseRecords.Single(x => x.Id == entity.Id));
        }

        public override Task<PatientCaseRecord> GetByIdAsync(string id)
        {
            return Task.FromResult(_mapper.Map<PatientCaseRecord>(_context.PatientCaseRecords.Where(x => x.Id == id).FirstOrDefault()));
        }

        public override Task<List<PatientCaseRecord>> GetByCondtionAsync(Expression<Func<DB.PatientCaseRecord, bool>> expression)
        {

            return Task.FromResult(_mapper.Map<List<PatientCaseRecord>>(
                _context.PatientCaseRecords
                .Where(expression)
                .AsEnumerable()));
        }

    }
}