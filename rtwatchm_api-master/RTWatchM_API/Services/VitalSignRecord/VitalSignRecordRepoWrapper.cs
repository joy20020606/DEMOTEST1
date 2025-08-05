using DB = RTWatchM_API.Models.DbRepository;
using RTWatchM_API.Models;

namespace RTWatchM_API.Services
{
    public partial class RepositoryWrapper
    {
        private readonly IRepoBaseService<DB.VitalSignRecord, VitalSignRecord, string> _vitalSignRecordRepositoryService = default;
        /// <inheritdoc/>
        public IRepoBaseService<DB.VitalSignRecord, VitalSignRecord, string> VitalSignRecordRepoService => _vitalSignRecordRepositoryService ?? new VitalSignRecordRepositoryService(_context, _mapper);

    }

}
