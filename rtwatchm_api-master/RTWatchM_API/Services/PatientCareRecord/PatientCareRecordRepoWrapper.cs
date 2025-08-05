using DB = RTWatchM_API.Models.DbRepository;
using RTWatchM_API.Models;

namespace RTWatchM_API.Services
{
    public partial class RepositoryWrapper
    {
        private readonly IRepoBaseService<DB.PatientCareRecord, PatientCareRecord, string> _patientCareRecordRepositoryService = default;

        /// <inheritdoc/>
        public IRepoBaseService<DB.PatientCareRecord, PatientCareRecord, string> PatientCareRecordRepoService => _patientCareRecordRepositoryService ?? new PatientCareRecordRepoService(_context, _mapper);
    }
}
