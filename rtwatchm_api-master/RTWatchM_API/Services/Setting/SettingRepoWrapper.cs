using DB = RTWatchM_API.Models.DbRepository;
using RTWatchM_API.Models;

namespace RTWatchM_API.Services
{
    public partial class RepositoryWrapper
    {
        private readonly IRepoBaseService<DB.Setting, Setting, string> _settingRepositoryService = default;

        /// <inheritdoc/>
        public IRepoBaseService<DB.Setting, Setting, string> SettingRepoService => _settingRepositoryService ?? new SettingRepoService(_context, _mapper);

    }

}
