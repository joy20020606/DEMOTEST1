using DB = RTWatchM_API.Models.DbRepository;
using RTWatchM_API.Models;

namespace RTWatchM_API.Services
{
    public partial class RepositoryWrapper
    {
        private readonly IRepoBaseService<DB.PatientCaseRecord, PatientCaseRecord, string> _myRecordRepositoryService = default;

        /// <inheritdoc/>
        public IRepoBaseService<DB.PatientCaseRecord, PatientCaseRecord, string> PatientCaseRecordRepoService => _myRecordRepositoryService ?? new PatientCaseRecordRepoService(_context, _mapper);

    }

}
