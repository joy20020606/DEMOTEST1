using DB = RTWatchM_API.Models.DbRepository;
using RTWatchM_API.Models;

namespace RTWatchM_API.Services
{
    public partial class RepositoryWrapper
    {
        private readonly IRepoBaseService<DB.DeviceMeasurement, DeviceMeasurement, string> _deviceMeasurementRepositoryService = default;
        /// <inheritdoc/>
        public IRepoBaseService<DB.DeviceMeasurement, DeviceMeasurement, string> DeviceMeasurementRepoService => _deviceMeasurementRepositoryService ?? new DeviceMeasurementRepoService(_context, _mapper);
    }
}
