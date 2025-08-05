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
    /// VitalSignLimitRecord 的資料倉儲
    /// </summary>
    public class VitalSignLimitRecordRepoService : RepoBaseService<DB.VitalSignLimitRecord, VitalSignLimitRecord, string>
    {
        private DB.FemetContext _context;
        private readonly IMapper _mapper;

        /// <summary>
        /// 初始化 <see cref="VitalSignLimitRecordRepoService"/>
        /// </summary>
        /// <param name="context"><see cref="DB.FemetContext"/></param>
        /// <param name="mapper">Auto mapper</param>
        public VitalSignLimitRecordRepoService(DB.FemetContext context, IMapper mapper) : base(context, mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        /// <inheritdoc/>
        public override void Update(VitalSignLimitRecord entity)
        {
            var data = _context.VitalSignLimitRecords.SingleOrDefault(x => x.Id == entity.Id);
            if (data == default)
            {
                _context.VitalSignLimitRecords.Add(_mapper.Map<DB.VitalSignLimitRecord>(entity));
            }
            else
            {
                _context.VitalSignLimitRecords.Update(_mapper.Map(entity, data));
            }
        }

        /// <inheritdoc/>
        public override void Delete(VitalSignLimitRecord entity)
        {
            _context.VitalSignLimitRecords.Remove(_context.VitalSignLimitRecords.Single(x => x.Id == entity.Id));
        }

        /// <inheritdoc/>
        public override Task<VitalSignLimitRecord> GetByIdAsync(string id)
        {
            return Task.FromResult(_mapper.Map<VitalSignLimitRecord>(
                _context.VitalSignLimitRecords
                .FirstOrDefault(x => x.Id == id)));
        }
    }
}