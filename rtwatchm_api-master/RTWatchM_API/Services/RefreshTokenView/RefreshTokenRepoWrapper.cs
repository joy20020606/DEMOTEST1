using DB = RTWatchM_API.Models.DbRepository;
using RTWatchM_API.Models;

namespace RTWatchM_API.Services
{
    public partial class RepositoryWrapper
    {
        private readonly IRepositoryReadOnlyService<DB.RefreshTokensView, RefreshTokensView, uint> _refreshTokenViewRepoService = default;

        /// <inheritdoc/>
        public IRepositoryReadOnlyService<DB.RefreshTokensView, RefreshTokensView, uint> RefreshTokenViewRepoService => _refreshTokenViewRepoService ?? new RefreshTokenViewRepoService(_memberContext, _mapper);

    }

}
