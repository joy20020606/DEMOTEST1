using AutoMapper;
using Microsoft.EntityFrameworkCore;
using RTWatchM_API.Contracts;
using RTWatchM_API.Models;
using System.Linq.Expressions;
using DB = RTWatchM_API.Models.DbRepository;

namespace RTWatchM_API.Services
{
    /// <summary>
    /// PatientCareRecord 的資料倉儲
    /// </summary>
    public class PatientCareRecordRepoService : RepoBaseService<DB.PatientCareRecord, PatientCareRecord, string>
    {
        private DB.FemetContext _context;
        private readonly IMapper _mapper;

        /// <summary>
        /// 初始化 <see cref="PatientCareRecordRepoService"/>
        /// </summary>
        /// <param name="context"><see cref="DB.FemetContext"/></param>
        /// <param name="mapper">Auto mapper</param>
        public PatientCareRecordRepoService(DB.FemetContext context, IMapper mapper) : base(context, mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        /// <inheritdoc/>
        public override void Update(PatientCareRecord entity)
        {
            var data = _context.PatientCareRecords.Single(x => x.Id == entity.Id);
            _context.PatientCareRecords.Update(_mapper.Map(entity, data));
        }

        /// <inheritdoc/>
        public override void Delete(PatientCareRecord entity)
        {
            _context.PatientCareRecords.Remove(_context.PatientCareRecords.Single(x => x.Id == entity.Id));
        }

        /// <inheritdoc/>
        public override Task<PatientCareRecord> GetByIdAsync(string id)
        {
            return Task.FromResult(_mapper.Map<PatientCareRecord>(_context.PatientCareRecords.Where(x => x.Id == id).FirstOrDefault()));
        }

        /// <inheritdoc/>
        public override Task<List<PatientCareRecord>> GetAllAsync()
        {
            return Task.FromResult(_mapper.Map<List<PatientCareRecord>>(
                _context.PatientCareRecords
                .AsEnumerable()));
        }

        public override Task<List<PatientCareRecord>> GetByCondtionAsync(Expression<Func<DB.PatientCareRecord, bool>> expression)
        {
            return Task.FromResult(_mapper.Map<List<PatientCareRecord>>(
                _context.PatientCareRecords
                .Where(expression)
                .AsEnumerable()));
        }
    }
}