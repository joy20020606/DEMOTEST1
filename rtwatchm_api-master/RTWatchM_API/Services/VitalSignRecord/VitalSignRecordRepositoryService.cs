using AutoMapper;
using Hanson.Common.Utils;
using Microsoft.EntityFrameworkCore;
using RTWatchM_API.Contracts;
using RTWatchM_API.Models;
using RTWatchM_API.Utils;
using System.Linq.Expressions;
using DB = RTWatchM_API.Models.DbRepository;

namespace RTWatchM_API.Services
{
    /// <summary>
    /// VitalSignRecord 的資料倉儲
    /// </summary>
    public class VitalSignRecordRepositoryService : RepoBaseService<DB.VitalSignRecord, VitalSignRecord, string>
    {
        private DB.FemetContext _context;
        private readonly IMapper _mapper;

        /// <summary>
        /// 初始化 <see cref="VitalSignRecordRepositoryService"/>
        /// </summary>
        /// <param name="context"><see cref="DB.FemetContext"/></param>
        /// <param name="mapper">Auto mapper</param>
        public VitalSignRecordRepositoryService(DB.FemetContext context, IMapper mapper) : base(context, mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        /// <inheritdoc/>
        public override void Create(VitalSignRecord entity)
        {
            _context.VitalSignRecords.Add(_mapper.Map<DB.VitalSignRecord>(entity));
        }

       

        /// <inheritdoc/>
        public override void Update(VitalSignRecord entity)
        {
            var id = CommonUtils.GetHashId(entity.CardId,entity.GroupNo,entity.MeasureTimestamp.ToString());
            var data = _context.VitalSignRecords.Single(x => x.Id == entity.Id);
            _context.VitalSignRecords.Update(_mapper.Map(entity, data, x => x.Items["Id"] = entity.Id));
        }

        /// <inheritdoc/>
        public override void Delete(VitalSignRecord entity)
        {
            _context.VitalSignRecords.Remove(_context.VitalSignRecords.Single(x => x.CardId == entity.CardId));
        }

        /// <inheritdoc/>
        public override Task<List<VitalSignRecord>> GetAllAsync()
        {

            return Task.FromResult(_mapper.Map<List<VitalSignRecord>>(
                _context.VitalSignRecords
                .Include(x => x.VitalSignDetails)
                .AsEnumerable()));
        }

        /// <inheritdoc/>
        public override Task<List<VitalSignRecord>> GetByCondtionAsync(Expression<Func<DB.VitalSignRecord, bool>> expression)
        {
            return Task.FromResult(_mapper.Map<List<VitalSignRecord>>(
                _context.VitalSignRecords
                .Where(expression)
                .Include(x => x.VitalSignDetails)
                .AsEnumerable()));
        }

        /// <inheritdoc/>
        public override Task<VitalSignRecord> GetByIdAsync(string id)
        {
            return Task.FromResult(_mapper.Map<VitalSignRecord>(
                _context.VitalSignRecords
                .Include(x => x.VitalSignDetails)
                .FirstOrDefault(x => x.Id == id)));
        }
    }
}