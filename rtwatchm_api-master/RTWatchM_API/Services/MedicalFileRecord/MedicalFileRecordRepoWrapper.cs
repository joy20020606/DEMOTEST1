using DB = RTWatchM_API.Models.DbRepository;
using RTWatchM_API.Models;

namespace RTWatchM_API.Services
{
    public partial class RepositoryWrapper
    {
        private readonly IRepoBaseService<DB.PatientFileRecord, MedicalFileRecord, string> _medicalFileRecordRepositoryService = default;
        /// <inheritdoc/>
        public IRepoBaseService<DB.PatientFileRecord, MedicalFileRecord, string> MedicalFileRecordRepoService => _medicalFileRecordRepositoryService ?? new MedicalFileRecordRepositoryService(_context, _mapper);

    }

}
