using DB = RTWatchM_API.Models.DbRepository;
using RTWatchM_API.Models;

namespace RTWatchM_API.Services
{
    public partial class RepositoryWrapper
    {
        private readonly IRepoBaseService<DB.MeasurementSummary, MeasurementSummary, string> _measurementSummaryRepositoryService = default;
        /// <inheritdoc/>
        public IRepoBaseService<DB.MeasurementSummary, MeasurementSummary, string> MeasurementSummaryRepoService => _measurementSummaryRepositoryService ?? new MeasurementSummaryRepoService(_context, _mapper);
    }
}
