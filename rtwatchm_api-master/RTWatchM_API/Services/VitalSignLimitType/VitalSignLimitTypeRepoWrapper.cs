using DB = RTWatchM_API.Models.DbRepository;
using RTWatchM_API.Models;

namespace RTWatchM_API.Services
{
    public partial class RepositoryWrapper
    {
        private readonly IRepoBaseService<DB.VitalSignLimitType, VitalSignLimitType, int> _vitalSignLimitTypeRepositoryService = default;
        /// <inheritdoc/>
        public IRepoBaseService<DB.VitalSignLimitType, VitalSignLimitType, int> VitalSignLimitTypeRepoService => _vitalSignLimitTypeRepositoryService ?? new VitalSignLimitTypeRepoService(_context, _mapper);
    }
}
