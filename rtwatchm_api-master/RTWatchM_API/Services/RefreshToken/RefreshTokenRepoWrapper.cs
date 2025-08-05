using DB = RTWatchM_API.Models.DbRepository;
using RTWatchM_API.Models;

namespace RTWatchM_API.Services
{
    public partial class RepositoryWrapper
    {
        private readonly IRepoBaseService<DB.RefreshToken, RefreshToken, uint> _refreshTokenRepoService = default;

        /// <inheritdoc/>
        public IRepoBaseService<DB.RefreshToken, RefreshToken, uint> RefreshTokenRepoService => _refreshTokenRepoService ?? new RefreshTokenRepoService(_memberContext, _mapper);

    }

}
