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
    /// DeviceMeasurementRepoService 的資料倉儲
    /// </summary>
    public class DeviceMeasurementRepoService : RepoBaseService<DB.DeviceMeasurement, DeviceMeasurement, string>
    {
        private DB.FemetContext _context;
        private readonly IMapper _mapper;

        /// <summary>
        /// 初始化 <see cref="DeviceMeasurementRepoService"/>
        /// </summary>
        /// <param name="context"><see cref="DB.FemetContext"/></param>
        /// <param name="mapper">Auto mapper</param>
        public DeviceMeasurementRepoService(DB.FemetContext context, IMapper mapper) : base(context, mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        /// <inheritdoc/>
        public override void Update(DeviceMeasurement entity)
        {
            var data = _context.DeviceMeasurements.Single(x => x.Id == entity.Id);
            _context.DeviceMeasurements.Update(_mapper.Map(entity, data));
        }

        /// <inheritdoc/>
        public override void Delete(DeviceMeasurement entity)
        {
            _context.DeviceMeasurements.Remove(_context.DeviceMeasurements.Single(x => x.Id == entity.Id));
        }

        /// <inheritdoc/>
        public override Task<DeviceMeasurement> GetByIdAsync(string id)
        {
            return Task.FromResult(_mapper.Map<DeviceMeasurement>(
                _context.DeviceMeasurements
                .FirstOrDefault(x => x.Id == id)));
        }
    }
}