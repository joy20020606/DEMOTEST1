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
    /// VitalSignLimitType 的資料倉儲
    /// </summary>
    public class DevicesRepoService : RepoBaseService<DB.Device, Device, string>
    {
        private DB.FemetContext _context;
        private readonly IMapper _mapper;

        /// <summary>
        /// 初始化 <see cref="DevicesRepoService"/>
        /// </summary>
        /// <param name="context"><see cref="DB.FemetContext"/></param>
        /// <param name="mapper">Auto mapper</param>
        public DevicesRepoService(DB.FemetContext context, IMapper mapper) : base(context, mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        /// <inheritdoc/>
        public override void Update(Device entity)
        {
            var data = _context.Devices.Single(x => x.DeviceId == entity.DeviceId);
            _context.Devices.Update(_mapper.Map(entity, data));
        }

        /// <inheritdoc/>
        public override void Delete(Device entity)
        {
            _context.Devices.Remove(_context.Devices.Single(x => x.DeviceId == entity.DeviceId));
        }

        /// <inheritdoc/>
        public override Task<Device> GetByIdAsync(string deviceId)
        {
            return Task.FromResult(_mapper.Map<Device>(
                _context.Devices
                .FirstOrDefault(x => x.DeviceId == deviceId)));
        }
    }
}