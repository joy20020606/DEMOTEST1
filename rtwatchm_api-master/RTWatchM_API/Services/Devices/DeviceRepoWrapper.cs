using DB = RTWatchM_API.Models.DbRepository;
using RTWatchM_API.Models;

namespace RTWatchM_API.Services
{
    public partial class RepositoryWrapper
    {
        private readonly IRepoBaseService<DB.Device, Device, string> _devicesRepositoryService = default;
        /// <inheritdoc/>
        public IRepoBaseService<DB.Device, Device, string> DevicesRepoService => _devicesRepositoryService ?? new DevicesRepoService(_context, _mapper);
    }
}
