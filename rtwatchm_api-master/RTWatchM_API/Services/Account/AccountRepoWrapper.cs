using DB = RTWatchM_API.Models.DbRepository;
using RTWatchM_API.Models;

namespace RTWatchM_API.Services
{
    public partial class RepositoryWrapper
    {
        private readonly IRepoBaseService<DB.Account, Account, string> _accountRepoService = default;

        /// <inheritdoc/>
        public IRepoBaseService<DB.Account, Account, string> AccountRepoService => _accountRepoService ?? new AccountRepositoryService(_memberContext, _mapper);

    }

}
