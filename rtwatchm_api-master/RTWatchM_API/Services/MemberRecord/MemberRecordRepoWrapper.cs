using DB = RTWatchM_API.Models.DbRepository;
using RTWatchM_API.Models;

namespace RTWatchM_API.Services
{
    public partial class RepositoryWrapper
    {
        private readonly IRepoBaseService<DB.MemberRecord, MemberRecord, string> _memberRecordRepositoryService = default;

        /// <inheritdoc/>
        public IRepoBaseService<DB.MemberRecord, MemberRecord, string> MemberRecordRepoService => _memberRecordRepositoryService ?? new MemberRecordRepoService(_context, _mapper);

    }

}
