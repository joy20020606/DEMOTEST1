using AutoMapper;
using RTWatchM_API.Models;
using DB = RTWatchM_API.Models.DbRepository;

namespace RTWatchM_API.Services
{
    /// <summary>
    /// DeviceMeasurementRepoService 的資料倉儲
    /// </summary>
    public class DeviceMeasurementViewRepoService : RepoReadOnlyBaseService<DB.DeviceMeasurementView, DeviceMeasurementView, string>
    {
        private DB.FemetContext _context;
        private readonly IMapper _mapper;

        /// <summary>
        /// 初始化 <see cref="DeviceMeasurementViewRepoService"/>
        /// </summary>
        /// <param name="context"><see cref="DB.FemetContext"/></param>
        /// <param name="mapper">Auto mapper</param>
        public DeviceMeasurementViewRepoService(DB.FemetContext context, IMapper mapper) : base(context, mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        /// <inheritdoc/>
        public override Task<DeviceMeasurementView> GetByIdAsync(string id)
        {
            return Task.FromResult(_mapper.Map<DeviceMeasurementView>(
                _context.DeviceMeasurementViews
                .FirstOrDefault(x => x.DeviceId == id)));
        }
    }
}