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
    /// MeasurementSummaryRepoService 的資料倉儲
    /// </summary>
    public class MeasurementSummaryRepoService : RepoBaseService<DB.MeasurementSummary, MeasurementSummary, string>
    {
        private DB.FemetContext _context;
        private readonly IMapper _mapper;

        /// <summary>
        /// 初始化 <see cref="MeasurementSummaryRepoService"/>
        /// </summary>
        /// <param name="context"><see cref="DB.FemetContext"/></param>
        /// <param name="mapper">Auto mapper</param>
        public MeasurementSummaryRepoService(DB.FemetContext context, IMapper mapper) : base(context, mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        /// <inheritdoc/>
        public override void Update(MeasurementSummary entity)
        {
            var data = _context.MeasurementSummaries.Single(x => x.Id == entity.Id);
            _context.MeasurementSummaries.Update(_mapper.Map(entity, data));
        }

        /// <inheritdoc/>
        public override void Delete(MeasurementSummary entity)
        {
            _context.MeasurementSummaries.Remove(_context.MeasurementSummaries.Single(x => x.Id == entity.Id));
        }

        /// <inheritdoc/>
        public override Task<MeasurementSummary> GetByIdAsync(string id)
        {
            return Task.FromResult(_mapper.Map<MeasurementSummary>(
                _context.MeasurementSummaries
                .FirstOrDefault(x => x.Id == id)));
        }
    }
}