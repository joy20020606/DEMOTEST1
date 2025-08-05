using DB = RTWatchM_API.Models.DbRepository;
using RTWatchM_API.Models;

namespace RTWatchM_API.Services
{
    public partial class RepositoryWrapper
    {
        private readonly IRepositoryReadOnlyService<DB.DeviceMeasurementView, DeviceMeasurementView, string> _deviceMeasurementViewRepositoryService = default;
        /// <inheritdoc/>
        public IRepositoryReadOnlyService<DB.DeviceMeasurementView, DeviceMeasurementView, string> DeviceMeasurementViewRepoService => _deviceMeasurementViewRepositoryService ?? new DeviceMeasurementViewRepoService(_context, _mapper);
    }
}
