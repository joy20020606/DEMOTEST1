using DB = RTWatchM_API.Models.DbRepository;
using RTWatchM_API.Models;

namespace RTWatchM_API.Services
{
    public partial class RepositoryWrapper
    {
        private readonly IRepoBaseService<DB.VitalSignLimitRecord, VitalSignLimitRecord, string> _vitalSignLimitRecordRepositoryService = default;
        /// <inheritdoc/>
        public IRepoBaseService<DB.VitalSignLimitRecord, VitalSignLimitRecord, string> VitalSignLimitRecordRepoService => _vitalSignLimitRecordRepositoryService ?? new VitalSignLimitRecordRepoService(_context, _mapper);
    }
}
