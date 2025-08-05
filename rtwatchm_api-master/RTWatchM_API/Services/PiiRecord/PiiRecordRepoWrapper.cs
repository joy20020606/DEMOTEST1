using DB = RTWatchM_API.Models.DbRepository;
using RTWatchM_API.Models;

namespace RTWatchM_API.Services
{
    public partial class RepositoryWrapper
    {
        private readonly IRepoBaseService<DB.PiiRecord, PiiRecord, int> _piiRecordRepositoryService = default;
        /// <inheritdoc/>
        public IRepoBaseService<DB.PiiRecord, PiiRecord, int> PiiRecordRepoService => _piiRecordRepositoryService ?? new PiiRecordRepoService(_context, _mapper);

    }

}
