using AutoMapper;
using Hanson.Common.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using RTWatchM_API.Contracts;
using RTWatchM_API.Services;
using Microsoft.AspNetCore.Authorization;
using RTWatchM_API.Models;
using RTWatchM_API.Utils;

namespace RTWatchM_API.Controllers
{
    /// <summary>
    /// 有關 Setting 的 API
    /// </summary>
    [Route("api/v1/setting")]
    [Produces("application/json")]
    [Authorize]
    public class SettingController : Controller
    {
        private const string CREATE_AT_ROUTE = "GetSettingByGroupNoAsync";

        private readonly NLog.Logger _logger = NLog.LogManager.GetCurrentClassLogger();
        private IRepositoryWrapper _repositoryWrapper;
        private IMapper _mapper;

        /// <summary>
        /// 初始化 <see cref="SettingController"/>
        /// </summary>
        /// <param name="repositoryWrapper">資料倉儲(DB Repository)</param>
        /// <param name="mapper">Auto mapper</param>
        public SettingController(IRepositoryWrapper repositoryWrapper, IMapper mapper)
        {
            _repositoryWrapper = repositoryWrapper;
            _mapper = mapper;
        }

        /// <summary>
        ///  取得指定的設定資料
        /// </summary>
        /// <param name="groupNo">指定的群組代碼</param>
        /// <returns>回傳<see cref="SettingContract"/></returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ScopeAuthorize(Scopes.ReadSetting)]
        [HttpGet("{groupNo}", Name = CREATE_AT_ROUTE)]
        public async Task<ActionResult<ResponseContract<SettingContract>>> GetSettingByGroupNoAsync([FromRoute(Name = "groupNo")] string groupNo)
        {
            try
            {
                var data = await _repositoryWrapper.SettingRepoService.GetByIdAsync(groupNo);
                var value = _mapper.Map<SettingContract>(data);
                return Ok(new ResponseContract<SettingContract>(value));
            }
            catch (Exception ex)
            {
                _logger.Warn(ex);
                return Ok(new ResponseContract<SettingContract>(new SettingContract()));
            }
        }
    }
}